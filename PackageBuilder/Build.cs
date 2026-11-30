using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ICSharpCode.SharpZipLib.Zip;
using Newtonsoft.Json;
using Nuke.Common;
using Nuke.Common.CI.GitHubActions;
using Nuke.Common.IO;
using Octokit;
using Scriban;
using Serilog;
using VRC.PackageManagement.Automation.Multi;
using VRC.PackageManagement.Core;
using VRC.PackageManagement.Core.Types.Packages;
using ProductHeaderValue = Octokit.ProductHeaderValue;
using ListingSource = VRC.PackageManagement.Automation.Multi.ListingSource;
using VPMVersion = VRC.PackageManagement.Core.Types.VPMVersion.Version;

namespace VRC.PackageManagement.Automation;

[GitHubActions(
    "GHTest",
    GitHubActionsImage.UbuntuLatest,
    On = [GitHubActionsTrigger.WorkflowDispatch, GitHubActionsTrigger.Push],
    EnableGitHubToken = true,
    AutoGenerate = false,
    InvokedTargets = [nameof(BuildRepoListing)])]
class Build : NukeBuild
{
    const string PackageManifestFilename = "package.json";
    const string WebPageIndexFilename = "index.html";
    const string VRCAgent = "VCCBootstrap/1.0";
    const int DownloadAttempts = 4;
    const int DownloadRetryBaseSeconds = 3;
    const string PackageListingPublishFilename = "index.json";
    const string WebPageAppFilename = "app.js";

    static HttpClient _http;

    // https://www.newtonsoft.com/json/help/html/T_Newtonsoft_Json_JsonSerializerSettings.htm
    static readonly JsonSerializerSettings JsonWriteOptions = new()
    {
        NullValueHandling = NullValueHandling.Ignore,
        Formatting = Formatting.Indented,
        Converters = new List<JsonConverter>
        {
            new PackageConverter(),
            new VersionListConverter()
        }
    };

    static readonly JsonSerializerSettings JsonReadOptions = new()
    {
        NullValueHandling = NullValueHandling.Ignore,
        Converters = new List<JsonConverter>
        {
            new PackageConverter(),
            new VersionListConverter()
        }
    };

    [Parameter("PackageName")] string CurrentPackageName = "com.vrchat.demo-template";

    [Parameter("Directory to save index into")] AbsolutePath ListPublishDirectory = RootDirectory / "docs";

    [Parameter("Filename of source json")] string PackageListingSourceFilename = "source.json";

    // assumes that "template-package-listings" repo is checked out in sibling dir for local testing, can be overriden
    [Parameter("Path to Target Listing Root")]
    AbsolutePath PackageListingSourceFolder = IsServerBuild
        ? RootDirectory.Parent
        : RootDirectory.Parent / "template-package-listing";

    [Parameter("Suffix to append to the listing package name and ID")] string PackageListingSuffix = "Listing";

    GitHubClient _client;

    private string _currentListingUrl;

    GitHubActions GitHubActions => GitHubActions.Instance;

    [Parameter("Path to existing index.json file, typically https://{owner}.github.io/{repo}/index.json")]
    public string CurrentListingUrl
    {
        get => _currentListingUrl ??
               $"https://{GitHubActions.RepositoryOwner}.github.io/{GitHubActions.Repository.Split('/')[1]}/{PackageListingPublishFilename}";

        set => _currentListingUrl = value;
    }

    // assumes that "template-package" repo is checked out in sibling dir to this repo, can be overridden
    [Parameter("Path to Target Package")]
    AbsolutePath LocalTestPackagesPath => RootDirectory.Parent / "template-package" / "Packages";

    AbsolutePath PackageListingSourcePath => PackageListingSourceFolder / PackageListingSourceFilename;
    AbsolutePath WebPageSourcePath => PackageListingSourceFolder / "Website";

    Target BuildRepoListing => _ => _
        .Executes(async () =>
        {
            ListingSource listSource;

            if (!File.Exists(PackageListingSourcePath))
            {
                var packagePath = RootDirectory.Parent / "Packages" / CurrentPackageName / PackageManifestFilename;
                if (!File.Exists(packagePath))
                {
                    Log.Error(
                        $"Could not find Listing Source at {PackageListingSourcePath} or Package Manifest at {packagePath}, you need at least one of them.");
                    return;
                }

                // Deserialize manifest from packagePath
                var manifest =
                    JsonConvert.DeserializeObject<VRCPackageManifest>(File.ReadAllText(packagePath), JsonReadOptions);
                listSource = MakeListingSourceFromManifest(manifest);
                if (listSource == null)
                {
                    Log.Error("Could not create listing source from manifest.");
                    return;
                }
            }
            else
            {
                // Get listing source
                var listSourceString = File.ReadAllText(PackageListingSourcePath);
                listSource = JsonConvert.DeserializeObject<ListingSource>(listSourceString, JsonReadOptions);
            }

            if (string.IsNullOrWhiteSpace(listSource.id))
            {
                listSource.id = $"io.github.{GetRepoOwner()}.{GetRepoName()}";
                Log.Warning(
                    $"Your listing needs an id. We've autogenerated one for you: {listSource.id}. If you want to change it, edit {PackageListingSourcePath}.");
            }

            // Get existing RepoList or create empty one, so we can reuse the packages it already lists
            var currentRepoListString = IsServerBuild ? await GetAuthenticatedString(CurrentListingUrl) : null;
            // GetAll() returns the internal list that is only filled by the Versions setter, and
            // the deserializer fills the existing dictionary in place instead of calling it, so
            // read the versions directly. Otherwise every run re-hashes every published zip.
            var currentPackages = currentRepoListString == null
                ? new()
                : JsonConvert.DeserializeObject<VRCRepoList>(currentRepoListString, JsonReadOptions)
                    .GetAllWithVersions().Values
                    .SelectMany(versionList => versionList.Versions.Values)
                    .OfType<VRCPackageManifest>()
                    .Where(package => !string.IsNullOrEmpty(package.Url))
                    .ToList();
            // Lookup used to carry published packages over instead of downloading them again
            var currentPackagesByUrl = currentPackages
                .GroupBy(package => package.Url)
                .ToDictionary(group => group.Key, group => group.First());
            Log.Information(
                $"Current listing already publishes {currentPackagesByUrl.Count} zip files, those will be kept without downloading them again.");

            // Make collection for constructed packages
            var packages = new List<VRCPackageManifest>();
            var possibleReleaseUrls = new List<string>();

            // Add packages from listing source if included
            if (listSource.packages != null)
                possibleReleaseUrls.AddRange(
                    listSource.packages?.SelectMany(info => info.releases)
                );

            // Add GitHub repos if included
            if (listSource.githubRepos != null && listSource.githubRepos.Count > 0)
                foreach (var ownerSlashName in listSource.githubRepos)
                    possibleReleaseUrls.AddRange(await GetReleaseZipUrlsFromGitHubRepo(ownerSlashName));

            // Add each release url to the packages collection if it's not already in the listing, and its zip is valid
            foreach (var url in possibleReleaseUrls)
            {
                Log.Information($"Looking at {url}");
                if (currentPackagesByUrl.TryGetValue(url, out var publishedPackage))
                {
                    // Keep the manifest we already published, it is already hashed and listed
                    Log.Information($"Current listing already contains {url}, keeping it");
                    packages.Add(publishedPackage);
                    continue;
                }

                var manifest = await HashZipAndReturnManifest(url);
                if (manifest == null)
                {
                    Log.Information($"Could not find manifest in zip file {url}, skipping.");
                    continue;
                }

                // Add package with updated manifest to collection
                Log.Information($"Found {manifest.Id} ({manifest.name}) {manifest.Version}, adding to listing.");
                packages.Add(manifest);
            }

            // download package manifest from other vpm repository
            if (listSource.vpmPackages != null)
                await LoadPackageInfo(listSource.vpmPackages, packages);

            // Copy listing-source.json to new Json Object
            Log.Information("All packages prepared, generating Listing.");
            var repoList = new VRCRepoList(packages)
            {
                name = listSource.name,
                id = listSource.id,
                author = listSource.author.name,
                url = listSource.url
            };

            // Server builds write into the source directory itself
            // So we dont need to clear it out
            if (!IsServerBuild)
                EnsureCleanDirectory(ListPublishDirectory);

            string savePath = ListPublishDirectory / PackageListingPublishFilename;
            repoList.Save(savePath);

            var indexReadPath = WebPageSourcePath / WebPageIndexFilename;
            var appReadPath = WebPageSourcePath / WebPageAppFilename;
            var indexWritePath = ListPublishDirectory / WebPageIndexFilename;
            var indexAppWritePath = ListPublishDirectory / WebPageAppFilename;

            var indexTemplateContent = File.ReadAllText(indexReadPath);

            var listingInfo = new
            {
                Name = listSource.name,
                Url = listSource.url,
                Description = listSource.description,
                InfoLink = new
                {
                    Text = listSource.infoLink?.text,
                    Url = listSource.infoLink?.url
                },
                Author = new
                {
                    Name = listSource.author.name,
                    Url = listSource.author.url,
                    Email = listSource.author.email
                },
                BannerImage = !string.IsNullOrEmpty(listSource.bannerUrl),
                BannerImageUrl = listSource.bannerUrl
            };

            Log.Information($"Made listingInfo {JsonConvert.SerializeObject(listingInfo, JsonWriteOptions)}");

            var latestPackages = packages.OrderByDescending(p => new VPMVersion(p.Version, true)).DistinctBy(p => p.Id)
                .ToList();
            Log.Information($"LatestPackages: {JsonConvert.SerializeObject(latestPackages, JsonWriteOptions)}");
            var formattedPackages = latestPackages.ConvertAll(p => new
            {
                Name = p.Id,
                Author = new
                {
                    Name = p.author?.name,
                    Url = p.author?.url
                },
                ZipUrl = p.url,
                License = p.license,
                LicenseUrl = p.licensesUrl,
                Keywords = p.keywords,
                Type = GetPackageType(p),
                p.Description,
                DisplayName = p.Title,
                p.Version,
                Dependencies = p.VPMDependencies.Select(dep => new
                    {
                        Name = dep.Key,
                        Version = dep.Value
                    }
                ).ToList()
            });

            var rendered = Template.Parse(indexTemplateContent).Render(
                new
                {
                    listingInfo,
                    packages = formattedPackages
                }, member => member.Name
            );

            File.WriteAllText(indexWritePath, rendered);

            var appJsRendered = Template.Parse(File.ReadAllText(appReadPath)).Render(
                new
                {
                    listingInfo,
                    packages = formattedPackages
                }, member => member.Name
            );
            File.WriteAllText(indexAppWritePath, appJsRendered);

            if (!IsServerBuild)
                CopyNewFiles(WebPageSourcePath, ListPublishDirectory);

            Log.Information($"Saved Listing to {savePath}.");
        });

    GitHubClient Client
    {
        get
        {
            if (_client == null)
            {
                _client = new(new ProductHeaderValue("VRChat-Package-Manager-Automation"));
                if (IsServerBuild)
                    _client.Credentials = new(GitHubActions.Token);
            }

            return _client;
        }
    }

    // Keeping this for now to ensure existing listings are not broken
    Target BuildMultiPackageListing => _ => _
        .Triggers(BuildRepoListing);

    static HttpClient Http
    {
        get
        {
            if (_http != null)
                return _http;

            _http = new();
            _http.DefaultRequestHeaders.UserAgent.ParseAdd(VRCAgent);
            return _http;
        }
    }

    public static int Main() => Execute<Build>(x => x.BuildRepoListing);

    ListingSource MakeListingSourceFromManifest(VRCPackageManifest manifest)
    {
        var result = new ListingSource
        {
            name = !string.IsNullOrWhiteSpace(PackageListingSuffix)
                ? $"{manifest.displayName} {PackageListingSuffix}"
                : $"{manifest.displayName}",
            id = !string.IsNullOrWhiteSpace(PackageListingSuffix)
                ? $"{manifest.name}.{PackageListingSuffix.ToLower()}"
                : $"{manifest.name}",
            author = new()
            {
                name = manifest.author?.name ?? "",
                url = manifest.author?.url ?? "",
                email = manifest.author?.email ?? ""
            },
            url = CurrentListingUrl,
            description = $"Listing for {manifest.displayName}",
            bannerUrl = "banner.png",
            githubRepos =
            [
                GitHubActions.Repository
            ]
        };
        return result;
    }

    async Task LoadPackageInfo(Dictionary<string, VpmPackageInfo> listSourceVpmPackages,
        List<VRCPackageManifest> packages)
    {
        var packagesByRepository = new Dictionary<string, List<(string id, VpmPackageInfo info)>>();

        // collect packages by repository to reduce request per repository
        foreach (var (packageId, package) in listSourceVpmPackages)
        {
            if (package.source == null)
            {
                Log.Error($"Source repositories for {packageId} is not defined! This package will be ignored.");
                continue;
            }

            if (!packagesByRepository.TryGetValue(package.source, out var packageInfos))
                packagesByRepository.Add(package.source, packageInfos = []);
            packageInfos.Add((packageId, package));
        }

        var knownPackages = CollectKnownPackages(listSourceVpmPackages, packages);

        // fetch packages
        var repositories = await Task.WhenAll(packagesByRepository.Select(p =>
            DownloadPackageManifestFromVpmRepository(p.Key, p.Value, knownPackages)));

        // add to packages
        foreach (var manifests in repositories)
            packages.AddRange(manifests);
    }

    HashSet<string> CollectKnownPackages(Dictionary<string, VpmPackageInfo> listSourceVpmPackages,
        List<VRCPackageManifest> packages)
    {
        var packageIds = new HashSet<string>();

        // packages in official / curated is known packages
        packageIds.UnionWith(Repos.Official.GetAllWithVersions().Keys);
        packageIds.UnionWith(Repos.Curated.GetAllWithVersions().Keys);

        // packages will be picked from other repositories are known packages
        packageIds.UnionWith(listSourceVpmPackages.Keys);

        // packages added to repository from URL or github repository are known packages
        packageIds.UnionWith(packages.Select(x => x.Id));

        return packageIds;
    }

    async Task<IEnumerable<VRCPackageManifest>> DownloadPackageManifestFromVpmRepository(string url,
        List<(string id, VpmPackageInfo info)> packages, HashSet<string> knownPackages)
    {
        Log.Information($"Downloading from vpm repository {url}");
        var response = await Http.GetAsync(url);
        var jsonText = await response.Content.ReadAsStringAsync();
        var repository = JsonConvert.DeserializeObject<VRCRepoList>(jsonText, Settings.JsonReadOptions);

        var result = new List<VRCPackageManifest>();

        foreach (var (packageId, packageInfo) in packages)
        {
            if (!repository.Versions.TryGetValue(packageId, out var versions))
            {
                Log.Warning($"{packageId} is not defined in {url}!");
                continue;
            }

            foreach (var (versionString, package) in versions.Versions)
            {
                if (!VPMVersion.TryParse(versionString, out var version))
                {
                    Log.Warning($"We found invalid version of {packageId} in {url}: {versionString}");
                    continue;
                }

                if (!packageInfo.includePrerelease && version.IsPreRelease) continue;
                // TODO: add option to specify include version range

                // In Settings.JsonReadOptions, we have JsonConverter that deserializes IVRCPackage with VRCPackageManifest
                // so this cast should not be failed.
                if (package is not VRCPackageManifest manifest)
                {
                    Log.Error("logic failure: deserialized IVRCPackage is not VRCPackageManifest!");
                    continue;
                }

                Log.Information($"Found {PackageName(manifest)} {manifest.Version}, adding to listing.");
                result.Add(manifest);

                // if there are unknown dependency packages, warn
                if (!manifest.VPMDependencies.Keys.All(knownPackages.Contains))
                    // TODO: should this be error and omit from package listing?
                    Log.Warning(
                        $"We found some missing dependency packages in {packageId} version {version}: " +
                        string.Join(", ", manifest.VPMDependencies.Keys.Where(dep => !knownPackages.Contains(dep))));
            }
        }

        return result;
    }

    string PackageName(VRCPackageManifest manifest) =>
        string.IsNullOrEmpty(manifest.displayName) ? manifest.name : $"{manifest.name} ({manifest.displayName})";

    async Task<List<string>> GetReleaseZipUrlsFromGitHubRepo(string ownerSlashName)
    {
        // Split string into owner and repo, or skip if invalid.
        var parts = ownerSlashName.Split('/');
        if (parts.Length != 2)
        {
            Log.Fatal($"Could not get owner and repository from included repo info {parts}.");
            return null;
        }

        var owner = parts[0];
        var name = parts[1];

        var targetRepo = await Client.Repository.Get(owner, name);
        if (targetRepo == null)
        {
            Assert.Fail($"Could not get remote repo {owner}/{name}.");
            return null;
        }

        // Go through each release
        var releases = await Client.Repository.Release.GetAll(owner, name);
        if (releases.Count == 0)
        {
            Log.Information($"Found no releases for {owner}/{name}");
            return null;
        }

        var result = new List<string>();

        foreach (var release in releases)
            result.AddRange(release.Assets.Where(asset => asset.Name.EndsWith(".zip"))
                .Select(asset => asset.BrowserDownloadUrl));

        return result;
    }

    string GetPackageType(IVRCPackage p)
    {
        var result = "Any";
        var manifest = p as VRCPackageManifest;
        if (manifest == null) return result;

        if (manifest.ContainsAvatarDependencies()) result = "Avatar";
        else if (manifest.ContainsWorldDependencies()) result = "World";

        return result;
    }

    async Task<VRCPackageManifest> HashZipAndReturnManifest(string url)
    {
        using (var response = await GetZipResponse(url))
        {
            // Get manifest or return null
            var bytes = await response.Content.ReadAsByteArrayAsync();
            var manifestBytes = GetFileFromZip(bytes, PackageManifestFilename);
            if (manifestBytes == null) return null;

            var manifestString = Encoding.UTF8.GetString(manifestBytes);
            var manifest = VRCPackageManifest.FromJson(manifestString);
            var hash = GetHashForBytes(bytes);
            manifest.zipSHA256 = hash; // putting the hash in here for now
            // Point manifest towards release
            manifest.url = url;
            return manifest;
        }
    }

    // Release assets are rate limited per IP for anonymous requests, and a listing build
    // touches hundreds of them, so download with the token and retry the transient answers
    // instead of failing the whole listing on one bad response.
    async Task<HttpResponseMessage> GetZipResponse(string url)
    {
        for (var attempt = 1;; attempt++)
        {
            var response = await GetAuthenticatedResponse(url);
            if (response.IsSuccessStatusCode) return response;

            var status = $"{(int)response.StatusCode} {response.ReasonPhrase}";
            var retryable = IsTransientStatusCode(response.StatusCode) ||
                            response.StatusCode == HttpStatusCode.Forbidden && IsRateLimited(response);
            response.Dispose();

            if (!retryable || attempt >= DownloadAttempts)
                Assert.Fail($"Could not download {url} ({status}) after {attempt} attempt(s)");

            var delay = TimeSpan.FromSeconds(DownloadRetryBaseSeconds * Math.Pow(3, attempt - 1));
            Log.Warning(
                $"Download of {url} returned {status}, retrying in {delay.TotalSeconds:0}s (attempt {attempt}/{DownloadAttempts}).");
            await Task.Delay(delay);
        }
    }

    static bool IsTransientStatusCode(HttpStatusCode statusCode)
    {
        switch (statusCode)
        {
            case HttpStatusCode.RequestTimeout:
            case HttpStatusCode.TooManyRequests:
            case HttpStatusCode.InternalServerError:
            case HttpStatusCode.BadGateway:
            case HttpStatusCode.ServiceUnavailable:
            case HttpStatusCode.GatewayTimeout:
                return true;
            default:
                return false;
        }
    }

    static bool IsRateLimited(HttpResponseMessage response)
    {
        if (response.Headers.RetryAfter != null) return true;
        if (response.Headers.TryGetValues("X-RateLimit-Remaining", out var remaining))
            return remaining.Any(value => value == "0");

        return false;
    }

    static void EnsureCleanDirectory(AbsolutePath path)
    {
        if (Directory.Exists(path))
            Directory.Delete(path, true);

        Directory.CreateDirectory(path);
    }

    // Copies the files the target does not have yet, which is the merge/skip behaviour the
    // listing used to get from Nuke's FileSystemTasks (removed in newer Nuke versions).
    static void CopyNewFiles(AbsolutePath source, AbsolutePath target)
    {
        Directory.CreateDirectory(target);
        foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
        {
            var destination = Path.Combine(target, Path.GetRelativePath(source, file));
            if (File.Exists(destination)) continue;

            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination);
        }
    }

    static byte[] GetFileFromZip(byte[] bytes, string fileName)
    {
        byte[] ret = null;
        var stream = new MemoryStream(bytes);
        var zf = new ZipFile(stream);
        var ze = zf.GetEntry(fileName);

        if (ze != null)
        {
            var s = zf.GetInputStream(ze);
            ret = new byte[ze.Size];
            s.Read(ret, 0, ret.Length);
        }

        return ret;
    }

    static string GetHashForBytes(byte[] bytes)
    {
        using (var hash = SHA256.Create())
            return string.Concat(hash
                .ComputeHash(bytes)
                .Select(item => item.ToString("x2")));
    }

    async Task<HttpResponseMessage> GetAuthenticatedResponse(string url)
    {
        using (var requestMessage =
               new HttpRequestMessage(HttpMethod.Get, url))
        {
            requestMessage.Headers.Accept.ParseAdd("application/octet-stream");
            if (IsServerBuild)
                requestMessage.Headers.Authorization =
                    new("Bearer", GitHubActions.Token);

            return await Http.SendAsync(requestMessage);
        }
    }

    async Task<string> GetAuthenticatedString(string url)
    {
        var result = await GetAuthenticatedResponse(url);
        if (result.IsSuccessStatusCode)
            return await result.Content.ReadAsStringAsync();

        Log.Error($"Could not download manifest from {url}");
        return null;
    }

    #region Methods wrapped for GitHub / Local Parity

    string GetRepoName() =>
        IsServerBuild
            ? GitHubActions.Repository.Replace($"{GitHubActions.RepositoryOwner}/", "")
            : CurrentPackageName;

    string GetRepoOwner() => IsServerBuild ? GitHubActions.RepositoryOwner : "LocalTestOwner";

    #endregion
}