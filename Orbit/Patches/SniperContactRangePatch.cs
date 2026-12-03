using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using Orbit.Systems;
using SPTushonka.Reflection.Patching;

namespace Orbit.Patches;

internal sealed class SniperContactRangePatch : ModulePatch
{
    private static bool _failed;
    // SPT 5.0: GetAdditionalSensorDistance is inlined into EnemyInfo.CheckLookEnemy on 1.3.5 (PatchCheck). Its result
    // is passed to EnemyPartVision.CalculatePartVisibility (CallerCount 2) as addSensorDistance, so widen it there.
    // Hot path (every bot, enemy and body part): returns at once while no sniper contact is active.
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(EnemyPartVision), nameof(EnemyPartVision.CalculatePartVisibility));

    [PatchPrefix, HarmonyPriority(Priority.Last)]
    internal static void Prefix(BotOwner owner, EnemyPart enemyPart, ref float addSensorDistance)
    {
        if (_failed || !SniperContactRange.AnyActive) return;
        try { SniperContactRange.Extend(owner, enemyPart?.EnemyPlayer, ref addSensorDistance); }
        catch (Exception error)
        {
            _failed = true;
            Log.Warning($"SNIPER TRACK: range integration disabled, ordinary vision retained: {error.Message}");
        }
    }
}
