# ORBIT on SPT 5.0: changes beyond the port

The SPT 5.0 port (IL2CPP, BepInEx 6, game 1.3.5) keeps ORBIT's behaviour. These are the changes that go beyond
making it build and run. Each one is marked `SPT 5.0 port` in the source.

## Shootable padlocks (game 1.3)

Since 1.3, some keyless doors and loot crates are shut with a padlock that a player shoots off. Customs has the
most. Vanilla bot code has no handling for them.

ExpandedNavmesh owns the rules (`ExpandedNavmesh.PadlockApi`), so they hold for every bot brain (vanilla, SAIN,
COMET, ORBIT):
- A padlocked doorway stays open in the navmesh. Before, it was carved shut like any locked door, so a popped padlock
  left a doorway nobody could path through (Customs Old Gas to the train).
- A bot that reaches the door from the padlock side unlocks it. This stands in for shooting the lock. The padlock
  drops, and a shot sounds.
- The far side never opens. A bot that reaches it there is refused, and the doorway is carved shut for 90 seconds so
  it routes round instead of running on the spot.

ORBIT's part (`Orbit/Helpers/PadlockBridge.cs`, found by name, so ORBIT runs the same without ExpandedNavmesh):
- **No force-unlock of padlocked doors.** `MultiStepAccess.CanForceUnlock`, the live unlock in `MovementSystem` and
  `GhostUnlockDoor` skip padlocked doors. Unlocking one directly would open it from either side.
- **Padlocked crates are lootable.** `LootContainerAction` and `OrbitLootHandler` used to skip every locked container.
  A padlocked crate is now opened when the bot gets to it, the same way as the Shoreline cottage safe:
  unlock, then open. The log line is `PADLOCK LOOT`.

## Old Gas rail gate links use the map's agent type

`OldGasRailGate` adds runtime navmesh links. A link made for agent type 0 is valid but never joins the Customs
navmesh, whose agent type is 1479372276. `Orbit/Helpers/NavAgent.cs` takes the agent type from ExpandedNavmesh
(`PadlockApi.NavAgentType`) when it is installed, else from the map's largest `NavMeshData`, cached per raid. With
ExpandedNavmesh's patched mesh the emptied stock mesh is just as large and reports type 0, so the largest-mesh guess
alone could pick wrong.

## Other port fixes

- Container and loose loot are indexed after the loot spawn. On 5.0 the built-in gather ran before any loot existed,
  so bots had no loot waypoints.
- Containers with no `ItemOwner` are skipped. SPT 5.0 fills containers by group, and only filled ones get an owner,
  so looting the others failed every time. Airdrops are kept. Inactive (culled) containers are not opened.
- Raid-end `CleanUp` no longer throws after a bot extracts: despawned players are dropped from the game's player
  dictionaries (`Patches/DespawnedPlayerCleanupPatch.cs`, same as SAIN's).
- Handbook prices: items with no handbook node (the equipment root, pockets) are priced 0 from the server cache
  instead of asking the game, which logged an error per id.
- `PatrollingData.Unpause` threw on bots with no patrol point. `LootPatrolResumePatch` restores the patrol status
  in C#; the wake recipe calls `Unpause` only when there is a patrol point.
- `GameField.Find` looks members up without HarmonyX's warning per miss (ORBIT probes for members 1.3.5 removed).

## Hooks moved, and known degradations on 1.3.5

- Moved to live targets: `OrbitTickPatch` is ticked from `OrbitRunner.Update` (`AICoreController.Update` is
  inlined); `ManualFixedUpdateSkipPatch` → `BotMover.MovePlayer`; `SniperContactRangePatch` → a prefix on
  `EnemyPartVision.CalculatePartVisibility`; `GhostSpawnActivationPatch` → `BotOwner.Activate()` postfix;
  `AirdropReleasedPatch` → `ProcessFlyToAirdrop`; door collision reset runs on a timer after
  `IgnoreInteractionCollision(false)`.
- `Helpers/NativeShare.cs` skips any patch target whose native body is shared with other methods, and unpatches
  any that slips through (`NativeShare.Audit`).
- Not working on 1.3.5:
  - native ghost looting: 1.3.5 rewrote the game's looting, so bots that loot stay awake;
  - `NativeGhostReachDistancePatch` (`SetReachDist` is inlined);
  - death and extraction diagnostics (diagnostics only).
- Fika bridge: see "Fika 3.0.0 (2026-12-05)" below.

## Navmesh snap-back on stairs (2026-12-06)

- Game 1.3.5 changed `BotMover.SetPlayerToNavMesh`: it now also teleports the bot (`BotMover.Teleport` →
  `Player.Teleport`) when the link result is `extraConnect`. On 4.1 only `superFail` teleported. ORBIT steers its own
  bots (`ManualFixedUpdateSkipPatch`), so a bot slightly off the navmesh on stairs or a ramp was pulled back about 2 m
  and walked the same stretch again (50 jumps in one 8 min Factory raid, RaidTest snap probe).
- `Patches/NavMeshLinkTeleportPatch.cs`: for bots ORBIT is steering, the teleport inside `SetPlayerToNavMesh` is held
  back and done only on `superFail`, as on 4.1. Bots in a mover handoff (`OrbitMoverHandoff*`) and every other
  teleport are unchanged. Same fix as SAIN's (`FixPatches.cs`).
- Proven: next Factory raid 18 jumps, none from `extraConnect`. What's left: ORBIT idle bots standing about 0.6 m
  above the navmesh get set onto it by `SetPlayerToNavMesh=complete` and pop back up the next frame (vertical only;
  same call as 4.1).

## Empty guns after a fight (2026-12-06)

- ORBIT's `IdleAction` replaces the game's patrol logic, and nothing else calls `BotReload` while ORBIT owns the bot. A
  bot that left a fight with a low or empty gun kept it (seen: a PMC idled 7 minutes with an empty magazine in the gun
  and a full 20-round magazine in its rig). `Brain/PatrolReload.cs`, called from `IdleAction` every 10 s: a bot with
  free hands and no enemy reloads with the game's own `BotReload` when its gun is at or below 70% loaded, as SAIN does
  at peace. Only a fuller magazine is swapped in. Proven: Factory RaidTest raid, a PMC under ORBIT idle went from 21 to
  31 rounds through `BotReload.ReloadMagazine`.
- The game's `BotWeaponSelector.ManualUpdate` puts a bot back on its main gun once it has no enemy (or none seen for
  30 s), even when that gun is empty and nothing in the bot's gear fits it. A PMC that finished a fight on its second
  gun (18 rounds) was switched back to its empty AK each time ORBIT took over, three times in one raid, and met the next
  enemy with the empty gun. Raid 9 also had bots with two empty guns switching between them every 2 s. Same game code
  as 4.1. `Patches/EmptyMainWeaponPatch.cs` holds that switch only while the main gun has no rounds and no spare
  magazine with rounds (outside a gun) or loose rounds of its caliber are carried. Every other case runs the game's
  code. Only bots ORBIT is steering (`BotRoster.IsOrbitActive`, as the stairs patch); the first version touched every
  bot, which ORBIT should not do to other brains. Limits: it covers only `ManualUpdate`'s switch, not the game's
  `CanReloadPreCheck` switch to main (`CHANGE_TO_MAIN_WHEN_SUPPORT_NO_AMMO`); it skips the whole `ManualUpdate` call
  while it holds (4.1's body does nothing else of note; the 1.3.5 body can't be read). Logs `EMPTY MAIN GUN` once per
  bot at Warning (ORBIT's quiet log mode hides Info). Not yet seen holding in a raid: the case did not come up in the
  test raids after it was added. The first version (commit 467121e) did nothing: it read the guns with
  `ContainedItem as Weapon`, which is null in game because the slot types the item as `Item`. It now uses
  `TryCast<Weapon>()` (and `TryCast<Magazine>()` / `TryCast<Ammo>()` for the gear scan). COMET and SAIN now refuse a
  switch back to a main gun that holds fewer rounds (with spares) than the gun in hand, which covers this case too.
- Found with RaidTest's magazine probe: what looked like magazines swapping in the gun with no reload was the bot
  switching guns.

## Loot-session unfreeze at raid end (2026-12-06)

- When the raid ends, the game cancels running loot sessions while it tears the bots down, and the native
  `BotOwner.SetPose` in `OrbitLootHandler.UnfreezeBotAfterLootSession` threw a NullReferenceException (caught, logged
  as a warning). Seen twice (Interchange, Factory), both in the frames between the raid stopping and raid end.
  The unfreeze now returns at once when `AbstractGame.Status` is `Stopping` or `Stopped` (same check as
  `DespawnedPlayerCleanupPatch`). Not yet seen in a raid after the fix (the case comes up in about 1 raid in 7).

## Fika 3.0.0 (2026-12-05)

The Fika bridge (`Orbit.Fika`) is built again for Fika 3.0.0 (the IL2CPP build) and embedded in `ORBIT.dll`, as in
4.1. It is built only when `BepInEx/plugins/Fika/Fika.Core.dll` is in the SPT folder from `spt-path.txt`; without
Fika, `ORBIT.dll` has no bridge and logs that it is missing only when Fika is loaded.

- `Orbit.Fika.csproj`: net10.0 against Fika.Core 3.0.0 and the interop; the 4.1 project is `Orbit.Fika.csproj.41`.
- `WorldInteractiveObject.ForceLocalInteraction` is gone in 1.3.5. The 4.1 bridge skipped local-only doors and
  switches; now every door and switch is synced.
- `GameWorld.GetAlivePlayerBridgeByProfileID` is gone: the bridge finds the player, then its bridge by raid id.
- `Singleton<IFikaGame>` (managed T) is replaced by `FikaGlobals.FikaGame` for the raid clock.
- Door state apply sets `_interaction.Break`/`ResultState` through the interop properties (4.1 used reflection on
  a field, which finds nothing on IL2CPP and turned door sync off).
- `as`/`is` on game types (`Door`, `Switch`, `LootableContainer`, `Weapon`, `ObservedPlayer`, `FikaBot`) use
  `TryCast`.
- Fika 3.0.0 reads exit countdown times as Single (2.4 read Int32). The bridge's repair pass now re-applies the same
  value; the wire layout is unchanged.
- The bridge version (`ReleaseVersion` 1.3.0) and the packet protocol are unchanged.

## Multi-step operations: 1.3.5 scene names (2026-12-04)

Three operations dropped out on 1.3.5 with "required scene object missing". `MultiStepCatalog.cs` now:
- Finds exits by their 1.3.5 names as well as the old ones: Saferoom `ex_interchange_pmc_saferoom` (was
  `Saferoom Exfil`); ZB-013 `ex_customs_pmc_zb1013` (was `EXFIL_ZB013`). All Customs exits are `ex_customs_pmc_*`
  on 1.3.5; Reserve kept its `EXFIL_*` names.
- KIBA: the inner door is `door_Shopping_Mall_DesignMain_00000` (a `DoorSwitch`, a `Door` that fires a linked
  switch when opened; was `Shopping_Mall_DesignStuff_00049`). KIBA has its own alarm on 1.3.5 (`..._00057`
  `Node_Alarm_Kiba`) and console (`..._00059` `Node_Alarm_Kiba_Console`); the optional alarm step uses that console.
  The old IDs stay as fallbacks.
- When an operation still can't be built, the warning names the missing IDs and lists every interactive object
  within 40 m (`MULTISTEP: object near ...`), so a later game update's renames can be found from one raid.
- Proven in game (2026-12-04): a Customs bot chose ZB-013, pulled the warehouse power and set off for the Factory
  door; an Interchange bot chose Saferoom extraction; a KIBA bot turned the mall power on and reached the outer door.

## An Updates page (2026-12-05)

- Version 4.0.0 (was 3.5.0): the SPT 5.0 port is a full rewrite, so a major bump. `Plugin.cs` `OrbitVersion`/`ReleaseVersion`, `Orbit.Server` `ModMetadata` and csproj.
- New web UI page `/orbit/updates` (`Web/Pages/Updates.razor`, nav link "Updates"), with the notes in
  `Web/UpdateNotes.cs`. They ship in the DLL, so they show offline. Add an entry there for each new version.
