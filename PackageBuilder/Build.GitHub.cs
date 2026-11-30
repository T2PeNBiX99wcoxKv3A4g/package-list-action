using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Octokit;
using Serilog;
using ProductHeaderValue = Octokit.ProductHeaderValue;

namespace VRC.PackageManagement.Automation;

public partial class Build
{
    private async Task<List<string>> GetReleaseZipUrlsFromGitHubRepo(string ownerSlashName)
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
            throw new InvalidOperationException($"Could not get remote repo {owner}/{name}.");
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
    private GitHubClient Client
    {
        get
        {
            if (_client == null)
            {
                _client = new(new ProductHeaderValue("VRChat-Package-Manager-Automation"));
                if (IsServerBuild)
                    _client.Credentials = new(Settings.GitHubToken);
            }

            return _client;
        }
    }
}
