using System.Collections.Generic;
using EFT;
using Orbit.Entities;
using Orbit.Helpers;
using UnityEngine;

namespace Orbit.Systems;

// Only the awake contact handed off by a Ghost sniper receives this short, renewable allowance.
// Native/SAIN sight rays, field of view, visibility accumulation and shooting remain untouched.
internal sealed class SniperContactRange
{
    // SPT 5.0: keyed by native object (a wrapper can be replaced), cleared per raid.
    private static readonly GameTable<BotOwner, SniperContactRange> Active = new();
    internal readonly Agent Observer;
    internal readonly SniperPlan Plan;
    internal readonly Player Target;
    internal readonly EnemyInfo Enemy;
    internal float Reach, Until, NextPoll, LastSeen, NextReport, LastReport;
    internal float NativeCheckAt = -1, InputRange, EffectiveRange;
    internal readonly float Started = Time.time;
    internal int LastState = -1;

    internal SniperContactRange(Agent observer, SniperPlan plan, Player target, EnemyInfo enemy, float reach)
    {
        Observer = observer; Plan = plan; Target = target; Enemy = enemy; Reach = reach;
        Until = Time.time + 2f; LastSeen = Time.time;
        Active.Set(observer.Bot, this);
    }

    internal void Remove()
    {
        if (Active.TryGetValue(Observer.Bot, out var value) && Orbit.Helpers.Same.Ref(value, this))
            Active.Remove(Observer.Bot);
    }

    internal bool IsValid => ServerConfig.Rush.Enabled && Time.time <= Until
        && Plan.ContactObserver == Observer && !Observer.IsDormant && !Observer.Bot.IsDead
        && Observer.Bot.BotState == EBotState.Active && Observer.Bot.gameObject.activeInHierarchy
        && Orbit.Helpers.Same.Ref(Observer.Bot.Memory.GoalEnemy, Enemy)
        && Target.HealthController is { IsAlive: true } && !DormancySystem.IsDormantProfile(Target.ProfileId)
        && Target.AIData?.BotOwner is { IsDead: false, BotState: EBotState.Active } other
        && Observer.Bot.BotsGroup is { } group && other.BotsGroup != null
        && other.gameObject.activeInHierarchy && other.BotsGroup != group
        && group.IsEnemy(Enemy.Person);

    // SPT 5.0: EnemyInfo.GetAdditionalSensorDistance is inlined into CheckLookEnemy on 1.3.5. Its result reaches
    // EnemyPartVision.CalculatePartVisibility as addSensorDistance (once per body part), so the allowance is added there.
    internal static void Extend(BotOwner owner, IPlayer enemyPlayer, ref float additional)
    {
        if (Active.Count == 0 || owner == null || !Active.TryGetValue(owner, out var contact)
            || !Orbit.Helpers.Same.Ref(contact.Target, enemyPlayer) || !contact.IsValid) return;
        if (owner.LookSensor == null) return;
        var baseline = owner.LookSensor.VisibleDist;
        var reach = contact.Reach;
        // A negative value means the bot can't sense this part at all (flashed); keep it.
        if (!(reach > 0f && reach <= 400f) || float.IsNaN(baseline) || float.IsInfinity(baseline)
            || float.IsNaN(additional) || float.IsInfinity(additional) || additional < 0f) return;
        contact.NativeCheckAt = Time.time;
        contact.InputRange = baseline + additional;
        // Do not widen other enemies, or remove a larger legitimate SAIN bonus.
        if ((contact.Target.Position - contact.Observer.Position).sqrMagnitude <= reach * reach)
            additional = Mathf.Max(additional, reach - baseline);
        contact.EffectiveRange = baseline + additional;
    }

    internal static bool AnyActive => Active.Count > 0;
}
