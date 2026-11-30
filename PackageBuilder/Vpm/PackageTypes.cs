using System.Collections.Generic;
using System.Linq;

namespace VRC.PackageManagement.Automation.Vpm;

/// <summary>
/// Decides whether a package is meant for avatars or worlds by walking the dependencies it
/// declares, using the packages the listing already knows about. Nothing is read from an
/// installed VCC, so this works the same on a developer machine and on a build runner.
/// </summary>
public static class PackageTypes
{
    public const string Any = "Any";
    public const string Avatar = "Avatar";
    public const string World = "World";

    public static string Resolve(VrcPackageManifest manifest, IReadOnlyDictionary<string, VrcPackageManifest> latestById)
    {
        if (manifest == null) return Any;
        if (manifest.Id == VrcPackageManifest.AvatarDependency) return Avatar;
        if (manifest.Id == VrcPackageManifest.WorldDependency) return World;

        var reachable = CollectDependencies(manifest, latestById);
        if (reachable.Contains(VrcPackageManifest.AvatarDependency)) return Avatar;
        if (reachable.Contains(VrcPackageManifest.WorldDependency)) return World;

        return Any;
    }

    private static HashSet<string> CollectDependencies(VrcPackageManifest manifest, IReadOnlyDictionary<string, VrcPackageManifest> latestById)
    {
        var reachable = new HashSet<string>();
        var pending = new Queue<string>(manifest.VPMDependencies.Keys);

        while (pending.Count > 0)
        {
            var id = pending.Dequeue();
            if (!reachable.Add(id)) continue;

            if (latestById != null && latestById.TryGetValue(id, out var dependency))
            {
                foreach (var next in dependency.VPMDependencies.Keys)
                {
                    pending.Enqueue(next);
                }
            }
        }

        return reachable;
    }
}
