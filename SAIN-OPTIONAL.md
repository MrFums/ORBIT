# SAIN is optional on SPT 5.0: what changed, and how to undo it

ORBIT on SPT 4.1 requires SAIN. On SPT 5.0 it is optional, so ORBIT can be released before SAIN is. This file lists every change
made for that (2026-12-12). It is the only place the undo steps live. 4.1 is unchanged.

Every change in the C# source carries the tag `SAIN-OPTIONAL`: `grep -rn "SAIN-OPTIONAL" Orbit --include=*.cs`.

## Put SAIN back: paste one of these

**With SAIN installed, ORBIT already uses it.** `Plugin.SainLoaded` is then true and every changed line does what it did
before. So the short version is enough to require SAIN again.

**Short (recommended): require SAIN, keep the rest.**

> Read `SAIN-OPTIONAL.md` in the ORBIT for 5.0 repo and make SAIN a required dependency again: do edit 1, all the README.md edits and
> the UpdateNotes.cs edit. Leave the other edits alone. Then do the "After either version" steps.

**Full: remove every change, so the source is as it was when 5.0 still required SAIN.**

> Read `SAIN-OPTIONAL.md` in the ORBIT for 5.0 repo and undo everything in it: do every edit in order, then the "Tests" section, then the
> "After either version" steps. `grep -rn "SAIN-OPTIONAL\|SainLoaded\|SainGuid" Orbit --include=*.cs` must find nothing at the end.

For the short version, edit 1's replacement is right as it stands (the `SainGuid` constant stays, still used elsewhere).

### After either version

1. Check the SAIN being shipped against: its plugin GUID is still `me.sol.sain`. ORBIT finds SAIN's classes by name, so an
   official SAIN 5.0 may have renamed some. Start the game once and look in the log for `SainPersonality: reflection ready=True`,
   `SNIPER: SAIN distant shooting preference ready`, and no `failed to enable` line naming a Sain patch.
2. Build ORBIT and the server mod, run IcallReach and the test suite.
3. Run one raid with SAIN. The log must show `personality locked` lines saying `SAIN resolved`.
4. Delete this file (full version) or note the date here (short version).

## What each change does

| Where | With SAIN (as in 4.1) | Without SAIN |
|---|---|---|
| `Plugin.cs`, dependency | Loads after SAIN | Loads anyway |
| `Plugin.cs`, `SainLoaded` | true | false; every switch below reads it |
| `Plugin.cs`, three SAIN patches | Registered | Skipped, so no red errors in the log |
| `Plugin.cs`, `SainCleanupScopeReady` | Set when the SAIN patch is on | Set directly; before, Ghost Mode refused to put native bots to sleep (`sain-bridge`) |
| `Plugin.cs`, ORBIT layer priority | 19, just under SAIN's combat layer (20) | 21, just over the scavs' native search layer (20) |
| `OrbitBrainLayer.cs`, "is it fighting?" | SAIN's combat layer | A native layer of priority 40 or more, with an enemy |
| `Registries.cs`, PMC personality | Waits up to 30 s for SAIN's answer | Average at once |

## Not part of this: keep it

`LootPatrolBypassPatch` (`Orbit/Patches/BypassLayerPatches.cs`, one `EnableSafe` line in `Plugin.cs`) was added the same day, but it
fixes a separate 1.3.5 bug: the game renamed the scavs' `LootPatrol` layer, so ORBIT no longer removed it. It is needed
with SAIN too.

## The edits (current code -> before)

Files may use CRLF line endings; keep whatever the file has.

### Edit 1: `Orbit/Plugin.cs`

Find:

```csharp
// SAIN-OPTIONAL: soft on SPT 5.0 so ORBIT can ship before SAIN (4.1 requires it). How to undo: SAIN-OPTIONAL.md
[BepInDependency(SainGuid, BepInDependency.DependencyFlags.SoftDependency)]
```

Replace with:

```csharp
[BepInDependency("me.sol.sain")]
```

### Edit 2: `Orbit/Plugin.cs`

Find:

```csharp
    private const string SainGuid = "me.sol.sain"; // SAIN-OPTIONAL
```

Delete it.

### Edit 3: `Orbit/Plugin.cs`

Find:

```csharp
    /// <summary>SAIN-OPTIONAL. False: no SAIN, so awake bots fight with the game's own AI and every PMC squad is Average.</summary>
    internal static bool SainLoaded { get; private set; }
```

Delete it.

### Edit 4: `Orbit/Plugin.cs`

Find:

```csharp
        SainLoaded = Chainloader.PluginInfos.ContainsKey(SainGuid); // SAIN-OPTIONAL
```

Delete it.

### Edit 5: `Orbit/Plugin.cs`

Find:

```csharp
        if (SainLoaded) EnableSafe(new GhostSpawnSainContactPatch()); // SAIN-OPTIONAL
```

Replace with:

```csharp
        EnableSafe(new GhostSpawnSainContactPatch());
```

### Edit 6: `Orbit/Plugin.cs`

Find:

```csharp
        if (SainLoaded) EnableSafe(new NativeGhostSainCleanupPatch()); // SAIN-OPTIONAL
        else NativeGhostSystem.SainCleanupScopeReady = true; // SAIN-OPTIONAL: no SAIN cleanup to guard against
```

Replace with:

```csharp
        EnableSafe(new NativeGhostSainCleanupPatch());
```

### Edit 7: `Orbit/Plugin.cs`

Find:

```csharp
        if (SainLoaded) SniperSainDecisionPatch.Enable(); // SAIN-OPTIONAL
```

Replace with:

```csharp
        SniperSainDecisionPatch.Enable();
```

### Edit 8: `Orbit/Plugin.cs`

Find:

```csharp
        // SAIN-OPTIONAL: scavs' native "go and check that sound" layer is priority 20. SAIN removes it; without SAIN it took
        // sleeping scavs, whose bodies can't move, so ORBIT goes just above it (the native fight layers start at 47).
        BrainManager.AddCustomLayer(typeof(OrbitBrainLayer), brains, SainLoaded ? 19 : 21);
```

Replace with:

```csharp
        BrainManager.AddCustomLayer(typeof(OrbitBrainLayer), brains, 19);
```

### Edit 9: `Orbit/Plugin.cs`

Find:

```csharp
        if (!SainLoaded) Orbit.Log.Always( // SAIN-OPTIONAL
            "SAIN not installed: awake bots fight with the game's own AI, PMC squads use the Average personality");
```

Delete it.

### Edit 10: `Orbit/Brain/OrbitBrainLayer.cs`

Find:

```csharp
    // SAIN-OPTIONAL: without SAIN, the game's own fight layers sit at 47 and up on every brain ORBIT registers on, its request,
    // pursuit and patrol layers at 30 and below. Priority, not name: 1.3.5 renamed several of them.
    private const int NativeCombatPriority = 40;
```

Delete it.

### Edit 11: `Orbit/Brain/OrbitBrainLayer.cs`

Find:

```csharp
    {
        var layer = bot?.Brain?.BaseBrain?.CurLayerInfo; // SAIN-OPTIONAL
        return layer != null && IsCombatLayer(bot, layer.Name(), layer.Priority);
    }

    // SAIN-OPTIONAL. A native danger or malfunction layer only counts while the bot has an enemy.
    private static bool IsCombatLayer(BotOwner bot, string layerName, int priority)
    {
        return Plugin.SainLoaded ? layerName == SainCombatLayerName
            : priority >= NativeCombatPriority && bot.Memory?.GoalEnemy != null;
    }
```

Replace with:

```csharp
        => bot?.Brain?.BaseBrain?.CurLayerInfo?.Name() == SainCombatLayerName;
```

### Edit 12: `Orbit/Brain/OrbitBrainLayer.cs`

Find:

```csharp
        _sainCombatActive = InCombatLayer(BotOwner); // SAIN-OPTIONAL
```

Replace with:

```csharp
        _sainCombatActive = layerName == SainCombatLayerName;
```

### Edit 13: `Orbit/Brain/OrbitBrainLayer.cs`

Find:

```csharp
        var sainCombatNow = IsCombatLayer(BotOwner, layerName, layer.Priority); // SAIN-OPTIONAL
```

Replace with:

```csharp
        var sainCombatNow = layerName == SainCombatLayerName;
```

### Edit 14: `Orbit/Core/Registries.cs`

Find:

```csharp
        // SAIN-OPTIONAL: without SAIN there is nothing to wait for.
        var timedOut = !Plugin.SainLoaded || UnityEngine.Time.time >= squad.SainResolveDeadline;
```

Replace with:

```csharp
        var timedOut = UnityEngine.Time.time >= squad.SainResolveDeadline;
```

### Edit 15: `Orbit/Core/Registries.cs`

Find:

```csharp
        var reason = resolved ? "SAIN resolved" : Plugin.SainLoaded ? "timeout, lock to Average" : "no SAIN, lock to Average"; // SAIN-OPTIONAL
```

Replace with:

```csharp
        var reason = resolved ? "SAIN resolved" : "timeout, lock to Average";
```

### Edit 16: `README.md`

Find:

```markdown
- [BigBrain](https://sp-mod.com/mod/902/bigbrain)
```

Replace with:

```markdown
- [SAIN](https://sp-mod.com/mod/791/sain-solarints-ai-modifications-full-ai-combat-system-replacement)
- [BigBrain](https://sp-mod.com/mod/902/bigbrain)
```

### Edit 17: `README.md`

Find:

```markdown
> **Recommended: [SAIN](https://sp-mod.com/mod/791/sain-solarints-ai-modifications-full-ai-combat-system-replacement)**, once it is out for SPT 5.0. ORBIT runs without it on 5.0: bots then fight with the game's own AI, and every PMC squad uses the Average personality.

> **With SAIN, highly recommended: [SAIN Personality Mixer](https://github.com/Chazut/SAIN-Personality-Mixer).** This optional SAIN addon lets you set PMC personality chances in F12, regardless of level or gear, for more varied ORBIT behavior.
```

Replace with:

```markdown
> **Highly recommended: [SAIN Personality Mixer](https://github.com/Chazut/SAIN-Personality-Mixer).** This optional SAIN addon lets you set PMC personality chances in F12, regardless of level or gear, for more varied ORBIT behavior.
```

### Edit 18: `README.md`

Find:

```markdown
4. With SAIN: **turn SAIN extraction OFF** and save your SAIN preset.
```

Replace with:

```markdown
4. **Turn SAIN extraction OFF** and save your SAIN preset.
```

### Edit 19: `README.md`

Find:

```markdown
| **SAIN** | (Recommended, optional on SPT 5.0) Combat AI and PMC personalities. Turn its extraction OFF when using ORBIT extraction. |
```

Replace with:

```markdown
| **SAIN** | (Required) Turn its extraction OFF when using ORBIT extraction. |
```

### Edit 20: `Orbit.Server/Web/UpdateNotes.cs`

Find:

```csharp
                "SAIN is optional on SPT 5.0. Without it, bots fight with the game's own AI and every PMC squad uses the Average personality.",
```

Delete it.

## Tests

`tests/` is local only (gitignored). For the full version:

- `tests/BotExclusionHarness/BrainInitializationTests.cs`: delete the block from `// Without SAIN the game's own fight layers` to
  its `finally { ... }` line.
- `tests/BotExclusionHarness/prepare_brain.py`: remove `'    public static bool InCombatLayer('` and
  `'    private static bool IsCombatLayer('` from the marker list.
- `tests/BotExclusionHarness/ControlCompat.cs`: remove `SainLoaded`.
- `tests/GroundPlacementHarness/prepare_handoff.py`: remove the `IsCombatLayer` stub line.

Checked 2026-12-12: these 20 edits, applied to a copy, give back the earlier files exactly (plus the LootPatrol line above).

The dev tool RaidTest also runs without SAIN now (`RaidTestPlugin.HasSain`). It needs no undo.
