using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using VRC.PackageManagement.Automation.Vpm;

namespace VRC.PackageManagement.Automation;

/// <summary>
///     Everything the listing page needs, written next to <c>index.json</c> as <c>site.json</c>.
///     The page fetches this file, so publishing no longer has to render a template.
/// </summary>
public class SiteListing
{
    [JsonProperty(nameof(listing), Order = 1)]
    public SiteListingInfo listing { get; set; } = new();

    [JsonProperty(nameof(packages), Order = 2)]
    public Dictionary<string, SitePackage> packages { get; set; } = new();

    public void Save(string path) =>
        File.WriteAllText(path, JsonConvert.SerializeObject(this, VpmJson.WriteSettings));
}

public class SiteListingInfo
{
    [JsonProperty(nameof(url), Order = 1)] public string url { get; set; }

    [JsonProperty(nameof(name), Order = 2)]
    public string name { get; set; }

    [JsonProperty(nameof(description), Order = 3)]
    public string description { get; set; }

    [JsonProperty(nameof(author), Order = 4)]
    public SiteListingAuthor author { get; set; }

    [JsonProperty(nameof(infoLink), Order = 5)]
    public SiteLink infoLink { get; set; }

    [JsonProperty(nameof(bannerImage), Order = 6)]
    public bool bannerImage { get; set; }

    [JsonProperty(nameof(bannerImageUrl), Order = 7)]
    public string bannerImageUrl { get; set; }
}

public class SiteListingAuthor
{
    [JsonProperty(nameof(name), Order = 1)]
    public string name { get; set; }

    [JsonProperty(nameof(email), Order = 2)]
    public string email { get; set; }

    [JsonProperty(nameof(url), Order = 3)] public string url { get; set; }
}

public class SiteLink
{
    [JsonProperty(nameof(url), Order = 1)] public string url { get; set; }

    [JsonProperty(nameof(text), Order = 2)]
    public string text { get; set; }
}

public class SitePackage
{
    [JsonProperty(nameof(name), Order = 1)]
    public string name { get; set; }

    [JsonProperty(nameof(displayName), Order = 2)]
    public string displayName { get; set; }

    [JsonProperty(nameof(description), Order = 3)]
    public string description { get; set; }

    [JsonProperty(nameof(version), Order = 4)]
    public string version { get; set; }

    [JsonProperty(nameof(type), Order = 5)]
    public string type { get; set; }

    [JsonProperty(nameof(zipUrl), Order = 6)]
    public string zipUrl { get; set; }

    [JsonProperty(nameof(author), Order = 7)]
    public SitePackageAuthor author { get; set; }

    [JsonProperty(nameof(dependencies), Order = 8)]
    public Dictionary<string, string> dependencies { get; set; }

    [JsonProperty(nameof(keywords), Order = 9)]
    public List<string> keywords { get; set; }

    [JsonProperty(nameof(license), Order = 10)]
    public string license { get; set; }

    [JsonProperty(nameof(licensesUrl), Order = 11)]
    public string licensesUrl { get; set; }
}

public class SitePackageAuthor
{
    [JsonProperty(nameof(name), Order = 1)]
    public string name { get; set; }

    [JsonProperty(nameof(url), Order = 2)] public string url { get; set; }
}