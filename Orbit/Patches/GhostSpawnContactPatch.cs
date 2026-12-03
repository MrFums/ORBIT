using System.Reflection;
using Comfort.Common;
using EFT;
using HarmonyLib;
using Orbit.Core;
using SPTushonka.Reflection.Patching;

namespace Orbit.Patches;

// Record preparation separately from the first Active state. PostActivate also runs on wakes.
public class GhostSpawnRegistrationPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(BotOwner), nameof(BotOwner.PreActivate));
    [PatchPrefix]
    public static void Prefix(BotOwner __instance)
    {
        Orbit.Helpers.PerformanceJournal.Event("spawn-preactivate", __instance?.ProfileId);
        Orbit.Helpers.SpawnDeathDiagnostics.Register(__instance);
        OrbitSingleton<OrbitManager>.Instance?.DormancySystem.RegisterSpawn(__instance);
    }
}

public class GhostSpawnActivationPatch : ModulePatch
{
    // SPT 5.0: the BotState setter is inlined into its callers on 1.3.5 (never fires). BotOwner.Activate()
    // (4.1 method_10, CallerCount 1) is where a bot goes Active; RegisterFirstActivation is idempotent.
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(BotOwner), nameof(BotOwner.Activate), System.Type.EmptyTypes);

    [PatchPostfix]
    public static void Postfix(BotOwner __instance)
    {
        if (__instance != null && __instance.BotState == EBotState.Active)
        {
            Orbit.Helpers.PerformanceJournal.Event("body-active", __instance?.ProfileId);
            Orbit.Helpers.SpawnDeathDiagnostics.Register(__instance, active: true);
            OrbitSingleton<OrbitManager>.Instance?.DormancySystem.RegisterFirstActivation(__instance);
        }
    }
}

public class GhostSpawnContactPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.PropertySetter(typeof(BotMemory), "GoalEnemy") /* 4.1 read BotOwner.Memory's field type */;

    [PatchPrefix]
    public static bool Prefix(EnemyInfo value)
        => value == null || OrbitSingleton<OrbitManager>.Instance?.DormancySystem.DeferSpawnContact(value) != true;
}

// Also cover direct visibility writes before SetVisible marks the contact seen and
// synchronously calls CalcGoalForBot. SAIN normally reaches the CheckLookEnemy guard.
public class GhostSpawnFirstSightPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.SetVisible), new[] { typeof(bool) });

    [PatchPrefix]
    public static bool Prefix(EnemyInfo __instance, bool value)
    {
        if (!value || OrbitSingleton<OrbitManager>.Instance?.DormancySystem
                .DeferSpawnContact(__instance, firstSight: true, source: "first-sight") != true) return true;
        __instance.SetCanShoot(false);
        return false;
    }
}
