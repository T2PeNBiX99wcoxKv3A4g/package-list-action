using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Serilog;
using VRC.PackageManagement.Automation.Multi;
using VRC.PackageManagement.Automation.Vpm;

namespace VRC.PackageManagement.Automation;

public partial class Build
{
    private async Task LoadPackageInfo(Dictionary<string, VpmPackageInfo> listSourceVpmPackages,
        List<VrcPackageManifest> packages)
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

        var knownPackages = Build.CollectKnownPackages(listSourceVpmPackages, packages);

        // fetch packages
        var repositories = await Task.WhenAll(packagesByRepository.Select(p =>
            DownloadPackageManifestFromVpmRepository(p.Key, p.Value, knownPackages)));

        // add to packages
        foreach (var manifests in repositories)
            packages.AddRange(manifests);
    }
    private static HashSet<string> CollectKnownPackages(Dictionary<string, VpmPackageInfo> listSourceVpmPackages,
        List<VrcPackageManifest> packages)
    {
        var packageIds = new HashSet<string>();

        // packages will be picked from other repositories are known packages
        packageIds.UnionWith(listSourceVpmPackages.Keys);

        // packages added to repository from URL or github repository are known packages
        packageIds.UnionWith(packages.Select(x => x.Id));

        return packageIds;
    }
    private async Task<IEnumerable<VrcPackageManifest>> DownloadPackageManifestFromVpmRepository(string url,
        List<(string id, VpmPackageInfo info)> packages, HashSet<string> knownPackages)
    {
        Log.Information($"Downloading from vpm repository {url}");
        var response = await Http.GetAsync(url);
        var jsonText = await response.Content.ReadAsStringAsync();
        var repository = VrcRepoList.FromJson(jsonText);

        var result = new List<VrcPackageManifest>();

        foreach (var (packageId, packageInfo) in packages)
        {
            if (!repository.packages.TryGetValue(packageId, out var versions))
            {
                Log.Warning($"{packageId} is not defined in {url}!");
                continue;
            }

            foreach (var (versionString, manifest) in versions.versions)
            {
                if (!VpmVersion.TryParse(versionString, out var version))
                {
                    Log.Warning($"We found invalid version of {packageId} in {url}: {versionString}");
                    continue;
                }

                if (!packageInfo.includePrerelease && version.IsPreRelease) continue;
                // TODO: add option to specify include version range

                Log.Information($"Found {Build.PackageName(manifest)} {manifest.Version}, adding to listing.");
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
    private static string PackageName(VrcPackageManifest manifest) =>
        string.IsNullOrEmpty(manifest.displayName) ? manifest.name : $"{manifest.name} ({manifest.displayName})";
}
