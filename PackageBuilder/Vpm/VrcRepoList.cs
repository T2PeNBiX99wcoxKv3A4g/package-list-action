using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace VRC.PackageManagement.Automation.Vpm;

/// <summary>
/// The index.json of a VPM repository: repository metadata plus every published version of
/// every package, grouped per package id.
/// </summary>
public class VrcRepoList
{
    [JsonProperty(nameof(name), Order = 1)]
    public string name { get; set; }

    [JsonProperty(nameof(author), Order = 2)]
    public string author { get; set; }

    [JsonProperty(nameof(url), Order = 3)]
    public string url { get; set; }

    [JsonProperty(nameof(id), Order = 4)]
    public string id { get; set; }

    [JsonProperty(nameof(packages), Order = 5)]
    public Dictionary<string, VrcPackageVersionList> packages { get; set; } = new();

    [JsonIgnore]
    public IEnumerable<VrcPackageManifest> AllPackages =>
        packages.Values.SelectMany(versionList => versionList.versions.Values);

    public static VrcRepoList FromPackages(IEnumerable<VrcPackageManifest> manifests)
    {
        var repoList = new VrcRepoList();

        foreach (var manifest in manifests)
        {
            if (string.IsNullOrEmpty(manifest?.Id)) continue;

            if (!repoList.packages.TryGetValue(manifest.Id, out var versionList))
            {
                versionList = new VrcPackageVersionList();
                repoList.packages.Add(manifest.Id, versionList);
            }

            // The same version can be offered by more than one source; keep the first one.
            if (!versionList.versions.ContainsKey(manifest.Version))
            {
                versionList.versions.Add(manifest.Version, manifest);
            }
        }

        return repoList;
    }

    public static VrcRepoList FromJson(string json) =>
        JsonConvert.DeserializeObject<VrcRepoList>(json, VpmJson.ReadSettings);

    public void Save(string path) =>
        File.WriteAllText(path, JsonConvert.SerializeObject(this, VpmJson.WriteSettings));
}

public class VrcPackageVersionList
{
    [JsonProperty(nameof(versions))]
    public Dictionary<string, VrcPackageManifest> versions { get; set; } = new();
}
