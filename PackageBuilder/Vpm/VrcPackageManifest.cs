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

    [JsonProperty("name", Order = 1)]
    public string name { get; set; }

    [JsonProperty("displayName", Order = 2)]
    public string displayName { get; set; }

    [JsonProperty("version", Order = 3)]
    public string version { get; set; }

    [JsonProperty("unity", Order = 4)]
    public string unity { get; set; }

    [JsonProperty("description", Order = 5)]
    public string description { get; set; }

    // Null means "the package did not declare it", an empty dictionary means it declared
    // an empty one; the published listings keep that difference.
    [JsonProperty("dependencies", Order = 6)]
    public Dictionary<string, string> dependencies { get; set; }

    [JsonProperty("gitDependencies", Order = 7)]
    public Dictionary<string, string> gitDependencies { get; set; } = new();

    [JsonProperty("vpmDependencies", Order = 8)]
    public Dictionary<string, string> vpmDependencies { get; set; } = new();

    [JsonProperty("changelogUrl", Order = 9)]
    public string changelogUrl { get; set; }

    [JsonProperty("author", Order = 10)]
    public VrcPackageAuthor author { get; set; }

    [JsonProperty("documentationUrl", Order = 11)]
    public string documentationUrl { get; set; }

    [JsonProperty("keywords", Order = 12)]
    public List<string> keywords { get; set; }

    [JsonProperty("license", Order = 13)]
    public string license { get; set; }

    [JsonProperty("licensesUrl", Order = 14)]
    public string licensesUrl { get; set; }

    [JsonProperty("zipSHA256", Order = 15)]
    public string zipSHA256 { get; set; }

    [JsonProperty("url", Order = 16)]
    public string url { get; set; }

    [JsonProperty("legacyFolders", Order = 17)]
    public Dictionary<string, string> legacyFolders { get; set; } = new();

    [JsonProperty("legacyFiles", Order = 18)]
    public Dictionary<string, string> legacyFiles { get; set; } = new();

    [JsonProperty("legacyPackages", Order = 19)]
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
    [JsonProperty("name", Order = 1)]
    public string name { get; set; }

    [JsonProperty("email", Order = 2)]
    public string email { get; set; }

    [JsonProperty("url", Order = 3)]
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
