using System.IO;

namespace VRC.PackageManagement.Automation;

public partial class Build
{
    static void EnsureCleanDirectory(string path)
    {
        if (Directory.Exists(path))
            Directory.Delete(path, true);

        Directory.CreateDirectory(path);
    }
    string GetRepoName() => IsServerBuild ? _settings.RepositoryName : CurrentPackageName;
    string GetRepoOwner() => IsServerBuild ? _settings.RepositoryOwner : "LocalTestOwner";
}
