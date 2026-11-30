using System;
using SemVersion = SemanticVersioning.Version;

namespace VRC.PackageManagement.Automation.Vpm;

/// <summary>
/// A package version compared with SemVer 2.0 rules. Values that do not parse sort below every
/// valid version instead of failing the whole listing.
/// </summary>
public sealed class VpmVersion : IComparable<VpmVersion>
{
    private readonly SemVersion _version;

    private VpmVersion(SemVersion version) => _version = version;

    public bool IsPreRelease => _version.IsPreRelease;

    public static bool TryParse(string value, out VpmVersion version)
    {
        if (!string.IsNullOrWhiteSpace(value) && SemVersion.TryParse(value, out var parsed))
        {
            version = new VpmVersion(parsed);
            return true;
        }

        version = null;
        return false;
    }

    public static VpmVersion ParseOrLowest(string value) =>
        TryParse(value, out var version) ? version : new VpmVersion(new SemVersion(0, 0, 0));

    public int CompareTo(VpmVersion other) =>
        other == null ? 1 : _version.CompareTo(other._version);
}
