using System.Collections.Generic;
using Newtonsoft.Json;

namespace VRC.PackageManagement.Automation.Vpm;

/// <summary>
/// A package as it appears in a VPM repository listing and in the package.json inside a
/// published zip. Field names and their order follow the published listing, so an existing
/// listing can be read back and written out without changing its shape.
/// </summary>
public class VrcPackageManifest
{
    public const string AvatarDependency = "com.vrchat.avatars";
    public const string WorldDependency = "com.vrchat.worlds";

    [JsonProperty(nameof(name), Order = 1)]
    public string name { get; set; }

    [JsonProperty(nameof(displayName), Order = 2)]
    public string displayName { get; set; }

    [JsonProperty(nameof(version), Order = 3)]
    public string version { get; set; }

    [JsonProperty(nameof(unity), Order = 4)]
    public string unity { get; set; }

    [JsonProperty(nameof(description), Order = 5)]
    public string description { get; set; }

    // Null means "the package did not declare it", an empty dictionary means it declared
    // an empty one; the published listings keep that difference.
    [JsonProperty(nameof(dependencies), Order = 6)]
    public Dictionary<string, string> dependencies { get; set; }

    [JsonProperty(nameof(gitDependencies), Order = 7)]
    public Dictionary<string, string> gitDependencies { get; set; } = new();

    [JsonProperty(nameof(vpmDependencies), Order = 8)]
    public Dictionary<string, string> vpmDependencies { get; set; } = new();

    [JsonProperty(nameof(changelogUrl), Order = 9)]
    public string changelogUrl { get; set; }

    [JsonProperty(nameof(author), Order = 10)]
    public VrcPackageAuthor author { get; set; }

    [JsonProperty(nameof(documentationUrl), Order = 11)]
    public string documentationUrl { get; set; }

    [JsonProperty(nameof(keywords), Order = 12)]
    public List<string> keywords { get; set; }

    [JsonProperty(nameof(license), Order = 13)]
    public string license { get; set; }

    [JsonProperty(nameof(licensesUrl), Order = 14)]
    public string licensesUrl { get; set; }

    [JsonProperty(nameof(zipSHA256), Order = 15)]
    public string zipSHA256 { get; set; }

    [JsonProperty(nameof(url), Order = 16)]
    public string url { get; set; }

    [JsonProperty(nameof(legacyFolders), Order = 17)]
    public Dictionary<string, string> legacyFolders { get; set; } = new();

    [JsonProperty(nameof(legacyFiles), Order = 18)]
    public Dictionary<string, string> legacyFiles { get; set; } = new();

    [JsonProperty(nameof(legacyPackages), Order = 19)]
    public List<string> legacyPackages { get; set; }

    [JsonIgnore]
    public string Id => name;

    [JsonIgnore]
    public string Title => displayName;

    [JsonIgnore]
    public string Description => description;

    [JsonIgnore]
    public string Version => version;

    [JsonIgnore]
    public Dictionary<string, string> VPMDependencies => vpmDependencies ?? new Dictionary<string, string>();

    public static VrcPackageManifest FromJson(string json) =>
        JsonConvert.DeserializeObject<VrcPackageManifest>(json, VpmJson.ReadSettings);
}

public class VrcPackageAuthor
{
    [JsonProperty(nameof(name), Order = 1)]
    public string name { get; set; }

    [JsonProperty(nameof(email), Order = 2)]
    public string email { get; set; }

    [JsonProperty(nameof(url), Order = 3)]
    public string url { get; set; }
}

public static class VpmJson
{
    public static readonly JsonSerializerSettings ReadSettings = new()
    {
        NullValueHandling = NullValueHandling.Ignore
    };

    public static readonly JsonSerializerSettings WriteSettings = new()
    {
        NullValueHandling = NullValueHandling.Ignore,
        Formatting = Formatting.None
    };
}
