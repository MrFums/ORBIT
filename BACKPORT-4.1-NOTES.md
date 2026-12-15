# ORBIT 4.1 backport notes

Bugs found while porting ORBIT to SPT 5.0 that are also in 4.1 (3.5.0, `48781a8`; upstream `main` has no code
change since). Read these first; nothing has been backported. Each entry says whether the fix has been seen
working in a raid. Fixes are on the `spt5-port` branch; the full write-up is in `SPT5-PORT-CHANGES.md`.

Defaults are unchanged in every fix. None of them changes looting pace.

## Ready: raid-proven on 5.0, same code on 4.1

1. **Bots idle with an empty gun.** `IdleAction` replaces the patrol logic, and nothing calls `BotReload` while
   ORBIT owns the bot. Fix: `Brain/PatrolReload.cs`, every 10 s from `IdleAction`: free hands and no enemy, reload
   with the game's own `BotReload` when the gun is 70% loaded or less. Proven: 21 to 31 rounds in a Factory raid.

## Ready: same code on 4.1, not yet seen in a 5.0 raid

2. **Ledge gate trips on door thresholds.** `BotGroundPlacement.IsLedgeAt` casts one ray down. At some doorways
   it falls through a narrow seam between floor colliders and hits something more than 0.45 m lower, so the doorway
   becomes an avoided place and the bot can't leave the room (Customs, Abandoned Plant: a PMC re-planned for over a
   minute). Fix: before calling it a ledge, cast a 0.2 m sphere down from the same origin; floor within the 0.45 m
   step means the body walks over the seam.

3. **Loot priced without contents.** `ItemPriceLookup.GetPricePerSlot` prices the template only, so a 120-round
   ammo box counts about 500 roubles a cell and gets skipped as junk. Fix: price the whole stack and everything
   inside or attached (`GetContentsPrice`), as the backpack planner's `CargoValue` already does.

4. **Armour class read from the shell.** Since game 0.14 the class sits on the plates and inserts; the carrier or
   helmet shell reports class 0. `ArmorScorer` reads `armor.ArmorClass` on the shell, so every armour scores about
   the same and swaps come down to price. Fix: `ArmorScorer.EffectiveClass` takes the best class among the item and
   its slot children (not rig pocket cargo) and the durability of the weakest best-class part. Weights unchanged.
   `RigScorer` uses it for armoured rigs.

5. **Airdrop leg handed out forever.** An airdrop leg is a Synthetic waypoint. When its route is refused,
   `WaypointSystem.DeferRefusedLoot` clears the objective; `AirdropApproach` reads "assignment changed", and a new
   approach starts with its failure count at 0, so the same leg comes back every ~3 s. Fix: `DeferRefusedLoot`
   leaves an order the squad's `AirdropApproach` owns alone, so `Retry` counts the failure and gives up after three.

6. **Stuck rescue lands inside the same pocket.** The idle rescue and local escape accept a landing when the
   navmesh path from it is complete (`IsPathComplete`). A pocket joined to the map only through an edge the bot has
   already abandoned passes, so the rescue has nowhere better to go (Customs ditch, 85 s stuck). Fix:
   `IsPathCompleteForAgent` also refuses a path that crosses one of this bot's avoided places.

7. **Woken bot loots "with its mind".** A loot session started while the bot was a ghost runs data-only
   (`DormantMode`). If the bot wakes mid-session, `OrbitLootHandler.EnterGhost` has no counterpart, so the session
   keeps taking items instantly, with no kneel, in front of the player. Fix: `LootContainerAction.Tick` stops that
   session when the bot is awake and starts the same target again as an awake session 0.5 s later. Raid-proven on
   5.0 (server headless Customs, 2026-12-08). **Port it together with item 11**: the restart exposed it.

8. **Loot unfreeze throws at raid end.** The game cancels loot sessions while tearing bots down, and
   `BotOwner.SetPose` in `UnfreezeBotAfterLootSession` throws (caught, logged as a warning). Fix: return at once
   when `AbstractGame.Status` is `Stopping` or `Stopped`. Seen on 5.0 only; likely the same on 4.1.

9. **Stuck rescue hops through walls.** `TryLocalRescuePoint` and `ClearEscapeLanding` accept a landing on the
   other side of a wall (navmesh on both sides, path round the long way). Fix: refuse a landing within 9 m when a
   chest-height line to it hits a wall or door. Not raid-tested yet.

10. **Bot switches back to an empty main gun.** The game's `BotWeaponSelector.ManualUpdate` puts a bot back on its
    main gun once it has no enemy, even when that gun is empty with no spare ammo. Same game code as 4.1. Fix:
    `Patches/EmptyMainWeaponPatch.cs` holds that switch for ORBIT-steered bots only while the main gun is empty and
    nothing carried fits it. Not seen holding in a raid yet. SAIN and COMET now refuse the same switch.

11. **Parked weapon promoted before the wake settles.** A gun a sleeper took is parked in primary2 and promoted at
    the next awake loot session (`WeaponSwapper.PromotePendingAsync`), with no check that the wake has settled. On
    5.0 that came 0.5 s after a wake (via item 7): the game's draw threw in `ObjectsFactory.CreateItem`, the swap
    timed out, and the bot lost its hands and stuck at the next door with an error every frame. Fix: promote only
    once `GhostHandsResync` is clear, a hands controller exists, `GhostBodyTransition.Busy` is false, the selector is
    ready and no inventory operation runs; otherwise keep the note. Also `LootHandsRecovery` redraws when there is no
    hands controller at all. Not yet seen in a raid after the fix.

12. **Rush cycles partial legs round an unreachable site.** `RushPlan` sets `_retries = 0` on every arrival at a
    partial leg, progress or not, so a site whose every route is partial is never skipped as `unreachable`. The
    squad walks leg after leg round it until the rush travel timeout (seen on 5.0 Customs `ZoneGasStation 1`: two
    squads, about 10 minutes). Fix: reset the retries only when the leg ended at least 2 m closer to the target
    than the best so far; skip as `unreachable` after 3 legs in a row without progress (door legs and recorded
    routes unchanged). Applies to 4.1 as is (same code in 3.5.0).

13. **Multi-step exit with no NavMesh inside its trigger.** `ExfilArrival.IsInside` requires the trigger for
    conditional exits (ZB-013, D-2, Hermetic, Saferoom); when the gatherer found no interior point
    (`EXFIL NAV: ... no interior NavMesh point`) the bot stands at the approach point outside it forever. On 5.0
    Customs ZB-013 has no interior point. Fix: within 1.5 m of the approach point counts, for conditional exits
    without an interior point only. On 4.1 it matters only if a log shows that line for a multi-step exit.

14. **Bot boxed in by its own avoided place.** When a refused route's avoided place is right beside the bot
    (`route crosses abandoned edge ... no detour exists, route refused` repeating from one spot), every route is
    refused, the objective fails each time and the idle-island rescue never arms. Fix: in `AvoidRescuedEdges`, a
    searched refusal with the bot within 2 m of the point arms the idle rescue (as `TravelProgress` does for a failed
    route). 4.1 has `AvoidRescuedEdges` and the same avoid sources (ledge gate, rescued edges, exfil approach); the
    5.0 trigger was the new blocker avoid. Port it if a 4.1 log shows that line repeating from one position.

15. **Exits dropped at raid start.** `ExfilNavigation.TryInteriorPoint` probes three levels near the bottom of the
    trigger and `TryApproachPoint` only 0.5 m above it (2.5 m window, 15 m reach), so a tall trigger sunk into the
    ground or a navmesh ending short of the exit drops the exit (`EXFIL NAV: ... approach=unavailable`). On 1.3.5 this hit
    Lighthouse Path to Shoreline and Interchange Emercom, Railway and Scav Camp, and left North-spawned Lighthouse PMCs
    with no exit. Fix: more levels for tall triggers (lowest first), approach reach 25 m. Port it if a 4.1 log shows
    `approach=unavailable` for an exit bots should use.

16. **Scav squad pinned to a used-up cell.** `IsSquadIslanded` (3 failed dispatches, scavs only) pins the search to the
    squad's own cell until a dispatch succeeds. With nothing left in that cell it never succeeds, so a sleeping squad
    idles for the rest of the raid (`dispatch backoff` every 5 s). Fix in `SearchNear`: an empty pinned cell falls
    through to the neighbour scan. Same code on 4.1.

17. **Labs power-gated exits never usable.** `HasBotUnreachableRequirement` refused `WorldEvent` exits even after the
    power came on. Now skipped once the exit's status is `RegularMode`/`Countdown`. 4.1 source not checked here (no
    4.1 ORBIT tree on this machine); check `WaypointSystem` there for the same switch.

## Not ready

- **Old Gas gate hinge jam.** With the gate open, the navmesh corner through it hugs the hinge and bots stall
  there. Found on 5.0: game 1.3.5's gate prefab carries a static copy of the shut leaf
  (`Outside_Door_Metal_20_R_210-100_COLLIDER` / `_BALLISTIC_metalthin`, siblings of the leaf) that never moves.
  ORBIT now turns it off while the gate is open (`OldGasRailGate.StaticLeaf.cs`); not yet proven in a raid. Check
  whether 4.1's map (game 0.16.9) has that copy before porting: the `RAIL GATE PROBE` log lists it.
- **Door rubber-banding.** Testers saw bots pulled back at doors. The cause isn't known yet. A `BOT JUMP` log is in
  place to find it.
- **Stuck at doors, ladders and fences** (`STUCK PROBE`, door open, leaf detour, climb and blocker avoid). These
  stalls were found on 5.0 with rebaked doorways; it isn't known yet whether 4.1 has them.

## 5.0 only (nothing to backport)

- `extraConnect` teleport in `BotMover.SetPlayerToNavMesh` (new in game 1.3.5).
- PMCs reporting Side `Savage` (SPT 5.0); ORBIT now checks the role.
- `is` / `as` casts on interop items (IL2CPP); now `TryCast`.
- KIBA standing radius and door-own-geometry check (1.3.5 map), shootable padlocks (game 1.3), Old Gas agent type,
  1.3.5 multi-step scene names, 1.3.5 zones.
