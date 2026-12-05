using System;
using System.Reflection;
using EFT.Interactive;
using UnityEngine;

namespace Orbit.Helpers;

// SPT 5.0 port addition: 1.3 shootable padlocks (keyless doors and crates opened by shooting the lock).
// ExpandedNavmesh owns them (ExpandedNavmesh.PadlockApi): padlocked doorways stay in the navmesh, and any bot reaching one
// from the padlock side unlocks it; the far side never opens. ORBIT only has to
//  - never force-unlock a padlocked door itself (that would open it from either side), and
//  - open a padlocked crate when a bot arrives at it (it used to skip every locked container).
// Found by name, so ORBIT runs the same without it.
internal static class PadlockBridge
{
    private static readonly Func<WorldInteractiveObject, bool> IsPadlockedFn = Bind<Func<WorldInteractiveObject, bool>>("IsPadlocked");
    private static readonly Func<WorldInteractiveObject, Vector3, bool> CanOpenFromFn = Bind<Func<WorldInteractiveObject, Vector3, bool>>("CanOpenFrom");

    internal static bool Available => IsPadlockedFn != null;

    internal static bool IsPadlocked(WorldInteractiveObject target)
    {
        if (IsPadlockedFn == null || target == null) return false;
        try { return IsPadlockedFn(target); }
        catch { return false; }
    }

    internal static bool CanOpenFrom(WorldInteractiveObject target, Vector3 position)
    {
        if (CanOpenFromFn == null || target == null) return true;
        try { return CanOpenFromFn(target, position); }
        catch { return true; }
    }

    private static T Bind<T>(string name) where T : Delegate
    {
        try
        {
            var method = Type.GetType("ExpandedNavmesh.PadlockApi, ExpandedNavmesh")?.GetMethod(name, BindingFlags.Public | BindingFlags.Static);
            return method == null ? null : (T)Delegate.CreateDelegate(typeof(T), method);
        }
        catch
        {
            return null;
        }
    }
}
