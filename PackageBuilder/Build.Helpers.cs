using System.IO;

namespace VRC.PackageManagement.Automation;

public partial class Build
{
    private static void EnsureCleanDirectory(string path)
    {
        if (Directory.Exists(path))
            Directory.Delete(path, true);

        Directory.CreateDirectory(path);
    }

    private string GetRepoName() => IsServerBuild ? Settings.RepositoryName : CurrentPackageName;
    private string GetRepoOwner() => IsServerBuild ? Settings.RepositoryOwner : "LocalTestOwner";
}