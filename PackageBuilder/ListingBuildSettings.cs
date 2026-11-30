using System;
using System.IO;
using System.Linq;

namespace VRC.PackageManagement.Automation;

/// <summary>
///     Everything the listing build needs to know, taken from the command line and from the
///     environment the caller runs in. The names match the options the release workflows already
///     pass, so a caller does not have to change when the build entry point does.
/// </summary>
public class ListingBuildSettings
{
    /// <summary>Directory the caller checked this repository out into, published paths hang off it.</summary>
    public string RootDirectory { get; private init; } = Directory.GetCurrentDirectory();

    /// <summary>Directory the generated listing is written to.</summary>
    public string ListPublishDirectory { get; private init; }

    /// <summary>Package folder name under <c>Packages/</c>, used when no source.json exists.</summary>
    public string CurrentPackageName { get; private init; } = "com.vrchat.demo-template";

    public string PackageListingSourceFilename { get; private init; } = "source.json";

    public string PackageListingSourceFolder { get; private init; }

    /// <summary>Suffix appended to the generated listing name and id.</summary>
    public string PackageListingSuffix { get; private init; } = "Listing";

    /// <summary>Published listing used to skip zips that are already hashed and online.</summary>
    public string CurrentListingUrl { get; private init; }

    public bool IsServerBuild { get; private init; }

    public string GitHubToken { get; private init; }

    /// <summary><c>owner/name</c> of the repository that triggered the build, empty outside CI.</summary>
    public string Repository { get; private init; }

    public string RepositoryOwner =>
        string.IsNullOrWhiteSpace(Repository) ? "LocalTestOwner" : Repository.Split('/')[0];

    public string RepositoryName =>
        string.IsNullOrWhiteSpace(Repository)
            ? "LocalTestRepository"
            : Repository.Split('/').Last();

    public string RootDirectoryParent =>
        Directory.GetParent(RootDirectory)?.FullName ?? RootDirectory;

    private static bool IsRunningOnCi =>
        string.Equals(Environment.GetEnvironmentVariable("GITHUB_ACTIONS"), "true", StringComparison.OrdinalIgnoreCase);

    public static string Usage =>
        """
        Usage: PackageBuilder [BuildRepoListing] [options]

          --root <dir>                          Directory this repository was checked out into
          --list-publish-directory <dir>        Where the generated listing is written
          --current-package-name <id>           Package folder under Packages/, when there is no source.json
          --current-listing-url <url>           Published listing used to skip already hashed zips
          --package-listing-source-filename <f> Listing source file name (default: source.json)
          --package-listing-source-folder <dir> Directory holding the listing source and the site
          --package-listing-suffix <text>       Suffix for the generated listing name and id
        """;

    /// <summary>
    ///     Reads <c>--name value</c> options. A leading target name such as <c>BuildRepoListing</c>
    ///     is accepted and ignored, so existing invocations keep working.
    /// </summary>
    public static ListingBuildSettings Parse(string[] args)
    {
        var root = Path.GetFullPath(Option("root") ?? Directory.GetCurrentDirectory());
        var repository = Environment.GetEnvironmentVariable("GITHUB_REPOSITORY") ?? "";
        var owner = string.IsNullOrWhiteSpace(repository) ? "local" : repository.Split('/')[0];
        var name = string.IsNullOrWhiteSpace(repository) ? "listing" : repository.Split('/').Last();
        var sourceFolder = Option("package-listing-source-folder") ??
                           Path.Combine(Directory.GetParent(root)?.FullName ?? root,
                               IsRunningOnCi ? "" : "template-package-listing");

        return new()
        {
            RootDirectory = root,
            ListPublishDirectory = Path.GetFullPath(Option("list-publish-directory") ?? Path.Combine(root, "docs")),
            CurrentPackageName = Option("current-package-name") ?? "com.vrchat.demo-template",
            PackageListingSourceFilename = Option("package-listing-source-filename") ?? "source.json",
            PackageListingSourceFolder = Path.GetFullPath(sourceFolder),
            PackageListingSuffix = Option("package-listing-suffix") ?? "Listing",
            CurrentListingUrl = Option("current-listing-url") ??
                                $"https://{owner.ToLowerInvariant()}.github.io/{name}/index.json",
            IsServerBuild = IsRunningOnCi,
            GitHubToken = Environment.GetEnvironmentVariable("GITHUB_TOKEN"),
            Repository = repository
        };

        string Option(string name)
        {
            var index = Array.FindIndex(args,
                argument => string.Equals(argument, $"--{name}", StringComparison.OrdinalIgnoreCase));
            if (index < 0 || index + 1 >= args.Length) return null;
            return args[index + 1];
        }
    }
}