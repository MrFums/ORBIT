namespace Orbit.Server.Web;

/// <summary>Patch notes shown on the Updates page, newest first. They ship inside the mod, so they show offline. 1.0.0 is
/// ORBIT for SPT 5.0 (its own mod since 2026-12-15); the rest are Chazut's releases for SPT 4.1 and 4.0, from his GitHub
/// releases, shortened, and marked legacy in their titles (Chazut's own 1.0.0 among them).</summary>
public static class UpdateNotes
{
    public sealed record Section(string Heading, string[] Items);

    public sealed record Note(string Version, string Date, string Title, Section[] Sections)
    {
        /// <summary>A release of Chazut's original ORBIT (SPT 4.1/4.0), not of ORBIT for SPT 5.0.</summary>
        public bool Legacy => Title.Contains("legacy", StringComparison.OrdinalIgnoreCase);
    }

    public static readonly Note[] All =
    [
        new("1.0.0", "Unreleased", "SPT 5.0",
        [
            new("SPT 5.0", [
                "ORBIT for 5.0 starts again at 1.0.0. It carries on from Chazut's ORBIT 3.5.0 for SPT 4.1 and includes his 3.6.0 changes (patrol first aid and field surgery, the optional awake-bot limit in Ghost Mode, keyed PMC extractions, the parked BTR fix, stair and landing fixes). Where both fixed the same thing, the SPT 5.0 fix is kept. The 4.1 notes are below, marked legacy.",
                "Ported to SPT 5.0 (game 1.3.5) by Fums. Needs Pathing Fixes. Settings, presets and zones carry over.",
                "SAIN is optional on SPT 5.0. Without it, bots fight with the game's own AI and every PMC squad uses the Average personality.",
            ]),
            new("Labs", [
                "PMC squads power and call the main or med elevator, or open the hangar gate, to extract. Before, a squad carrying loot had no way out of Labs.",
                "Now and then (15% of Labs raids by default, set on the Multi-step page) a squad goes down to the technical level and turns the lights off. Bring night vision.",
            ]),
            new("Padlocks (new in game 1.3)", [
                "Bots open padlocked doors only from the padlock side, as a player shooting the lock would. The far side stays shut and they route round.",
                "Padlocked loot crates are opened and looted.",
                "PMCs that spawn behind the Old Gas padlocked gate on Customs walk up and shoot the padlock instead of standing there.",
            ]),
            new("Movement", [
                "Fixed bots stopping at some door thresholds as if they were a drop, and staying boxed in the room.",
                "Fixed the stuck-bot rescue putting a bot back in the pocket it couldn't get out of.",
                "Fixed bots that opened a door while asleep ending up cut off next to it and hopping on the spot. They step out of the door's way now.",
                "Fixed bots getting stuck on doors: a bot pressed against a shut door opens it, and one blocked by an open door walks round it.",
                "Fixed bots walking into fences and walls the walkable area runs through. They route round the spot now.",
                "Fixed bots jamming on the hinge side of the open Old Gas gate. The game leaves an invisible copy of the shut gate in the doorway, so ORBIT turns it off while the gate is open.",
                "Fixed squads replanning the same blocked airdrop route forever. They give up on that airdrop after three tries.",
                "Fixed squads on a rush wandering for minutes round a spot they couldn't reach. They move on after three tries that get no closer.",
                "Fixed a bot stuck behind something it can't walk through (a tarp, a fence) never being rescued when every way out passed that spot.",
                "Fixed exits ORBIT lost at raid start (Lighthouse Path to Shoreline and the grotto scav exit, Interchange Emercom, Railway, Scav Camp and the car exit), which left some squads with nowhere to extract.",
                "Fixed scav squads standing still for the rest of the raid after their target turned out to be unreachable.",
                "Fixed bots never reaching places at the end of long, winding routes (Reserve's D-2 bunker level), which the game's path search gave up on half way.",
                "Fixed bots catching the frame of narrow open doors (Customs gas station). They walk through the middle of the gap now.",
                "Fixed bots standing at the top of some stairs (Ground Zero) because a hidden map border made the step look like a drop.",
                "Fixed a bot pinned in place for minutes never getting the stuck-bot rescue.",
                "Fixed bots that closed a container while still using it freezing in place.",
                "Fixed bots spinning on the spot while looting bags at their feet.",
                "Bots that SAIN hands back for a moment hold still for a few seconds instead of turning to a new task and straight back.",
            ]),
            new("Looting", [
                "Fixed bots valuing ammo boxes, ammo stacks and modded guns as the bare item, so they left full ammo boxes behind as junk.",
                "Fixed bots judging armour and helmets without their plates (the class has been on the plates since game 0.14), so armour swaps were close to random.",
                "Fixed bots that woke up mid-loot finishing it with no animation, items jumping straight into their bag.",
                                "Fixed loot in rooms whose floor Pathing Fixes adds during the raid (Dorms 314 and others) being skipped all raid. Bots loot it once the floor is there.",
"Bots on patrol reload a gun that's 70% loaded or less.",
            ]),
            new("Factions", [
                "The settings for faction mods (UNTAR, RUAF, Black Division, ISB, Combine Soldiers, Rogues vs Raiders, Rook and Tombstone) are hidden: none is out for SPT 5.0 yet. ORBIT still picks them up once one is.",
                "Black Division and RUAF are in the base game now (1.3.5), so they get the same options as every other bot type: a Vanilla switch, area roaming, looting, Ghost sleep and Ghost hearing. ORBIT drives them by default, wherever they spawn (stock on Terminal and the Labs variant, or anywhere a spawn mod puts them). Black Division includes its squad leaders and their followers; RUAF snipers keep their posts; Wedge keeps his vanilla brain, like other bosses. ORBIT stays off on Icebreaker and Terminal.",
            ]),
            new("Zones", [
                "Interchange zones match the current map (Bear camp and two camp areas). The zone editor lists the new 1.3.5 zones on every map and drops the ones the game removed.",
            ]),
            new("Not tested yet", [
                "Fika: built for Fika 3.0.0, not tested in a co-op raid yet.",
            ]),
        ]),
        new("3.5.0", "2 Dec 2026", "SPT 4.1 legacy: full loot sweeps and smarter squad routes",
        [
            new("Looting", [
                "A loot objective has a 20% chance to become a full sweep: the squad checks every item and container it can reach in the area.",
                "After unlocking a door, bots go in and search what it opened up, Voron's hideout and the Shoreline cottage safe included.",
                "Each looter takes the nearest body. Bots keep mags, ammo, grenades, meds, keys and dogtags when making room.",
                "A bot that takes a gun off a body looks for mags or rounds for it.",
            ]),
            new("Quests and medicine", [
                "Squads pick quests that suit their level. A quest a player in the raid still needs gets picked more often.",
                "Bots top up on meds when they run low and heal on patrol.",
            ]),
            new("Movement", [
                "Woods lake extracts, the Old Gas pedestrian gate, squad spacing, doors and ledges all handled better. Door and ledge fixes by darkarchon.",
                "With COMET, ORBIT takes back over as soon as a fight ends.",
            ]),
            new("Performance", [
                "Quest checks spread over several frames, and less memory churn in inventory checks.",
            ]),
        ]),
        new("3.4.0", "28 Nov 2026", "SPT 4.1 legacy: smarter scavenging and smoother extractions",
        [
            new("New", [
                "A bot with a full bag can drop cheaper stuff to fit something better.",
                "Scav patrols can drift towards kill quests like Rite of Passage, Long Road and Safe Corridor.",
                "PMCs go prone next to a body to loot it, other bots crouch.",
                "Option to let bots take what's in your Pack 'n' Strap belt (off by default).",
            ]),
            new("Fixes", [
                "Bots find a way round to loot behind walls, tents and freight containers.",
                "Tarcone offices and Voron's hideout searched properly after unlocking.",
                "Reserve D-2 and Hermetic extracts resume after a fight. Fika packet error after extracting fixed.",
            ]),
        ]),
        new("3.3.0", "23 Nov 2026", "SPT 4.1 legacy",
        [
            new("New", [
                "Support for Fums' 1.3 Customs backport, with its own zones.",
                "Rush, sniper and other points placed off the walkable ground get moved to a reachable spot nearby.",
            ]),
            new("Fixes", [
                "Bots can loot an airdrop even when the crate's shell is in the way.",
                "PMCs going for ZB-014 on Woods unlock and open the gate.",
                "Bots stuck behind the same grenade danger take a detour. Bots leave your Pack 'n' Strap belt alone.",
            ]),
        ]),
        new("3.2.1", "19 Nov 2026", "SPT 4.1 legacy",
        [
            new("Fixes", [
                "Fixed an extract countdown error that stopped Fika sync loading on Fika 2.4.6 headless.",
            ]),
        ]),
        new("3.2.0", "19 Nov 2026", "SPT 4.1 legacy",
        [
            new("Changes", [
                "Squads spread out and check their flanks and rear while moving.",
                "Fika support is built in now: remove the old Orbit.Fika.dll.",
                "Fixes for door rushes at Dorms 314 and ULTRA Medical, corpse looting, and Fika car extracts.",
            ]),
        ]),
        new("3.1.1", "11 Nov 2026", "SPT 4.1 legacy",
        [
            new("Changes", [
                "Bots loot airdrops they reach instead of refusing, and keep a chosen airdrop through fights.",
                "Better camp, ambush and sniper spots, and squad members hold separate positions.",
                "Door and stuck-recovery fixes, and Ghost Mode fixes around inventory and waking.",
                "New public API so other mods can take a bot off ORBIT or keep it awake.",
            ]),
        ]),
        new("3.1.0", "31 Oct 2026", "SPT 4.1 legacy",
        [
            new("Changes", [
                "Review a preset before applying it, with a per-map preview of each changed zone and point.",
                "Camp points look for reachable cover inside their area.",
                "Bots no longer pick flare exits like Klimov Street. Loot extract thresholds raised.",
                "Debug exports from the host or headless only when asked for.",
            ]),
        ]),
        new("3.0.0", "26 Oct 2026", "SPT 4.1 legacy, with Fika addon 1.2.0",
        [
            new("New", [
                "Rush objectives: hunt spawns, search boss spots, loot marked rooms or custom targets.",
                "Sniper posts, ambushes and extract camping.",
                "Multi-step objectives: power, switches, keycards and doors for KIBA, ULTRA Medical, Saferoom, D-2, Hermetic and ZB-013.",
                "Airdrop detours, personality-based travel, squad regrouping, no-backpack extracts.",
            ]),
            new("Ghost Mode and performance", [
                "Ghost detection uses weather, light and night vision. Ghost snipers can spot awake enemies.",
                "More of the planning, pathing and looting spread over several frames.",
            ]),
            new("Fixes", [
                "Lots of fixes for doors, airdrops, ambushes, waking placement and floating guns.",
            ]),
        ]),
        new("2.1.1", "3 Oct 2026", "SPT 4.1 legacy",
        [
            new("Performance", [
                "Fixed a big stutter on first Ghost activity. Bot wake-ups spread out (50 ms apart by default).",
                "Performance logging that works with Quiet logging on.",
            ]),
            new("Looting", [
                "Squadmates follow the corpse looter and cover nearby, and resume their objective after.",
            ]),
        ]),
        new("2.1.0", "1 Oct 2026", "SPT 4.1 legacy",
        [
            new("Changes", [
                "Ghost movement for vanilla bots and factions (UNTAR, RUAF, ISB, Black Division and others).",
                "Ghosts meeting awake bots, simulated fights and fight sounds, and Ghost hearing.",
                "Personal presets, addon presets, undo and redo. Zone editor floors and filters.",
                "Lots of movement, extraction and rescue fixes.",
            ]),
        ]),
        new("2.0.0", "7 Sep 2026", "SPT 4.1 legacy",
        [
            new("New", [
                "Ghost Mode: far-off bots sleep and keep moving cheaply.",
                "Web config page and zone editor.",
                "Bots don't path through minefields or border zones. Area roaming sliders per faction (thanks Andrewgdewar).",
            ]),
        ]),
        new("1.3.0", "20 Aug 2026", "SPT 4.1 legacy",
        [
            new("Changes", [
                "SPT 4.1 support. Fika door fix, corpse fixes, smarter extracts, spawn rescue rework, White Tusk support.",
            ]),
        ]),
        new("1.2.1", "1 Jul 2026", "SPT 4.0 legacy",
        [
            new("Fixes", [
                "Bots stop at shut and locked doors and open them, and doors they open stay open.",
                "Bots go back to loot their own kills. 'Extract allowed for = None' blocks every extract.",
            ]),
        ]),
        new("1.2.0", "30 Jun 2026", "SPT 4.0 legacy",
        [
            new("Changes", [
                "Solo, emergency and loot extracts, and squad rally.",
                "Stuck bots free themselves, including ones spawned on a cut-off bit of map.",
                "Door unlocks only on the bot's own floor and nearby. Combine, Bloodhounds and ISB support.",
            ]),
        ]),
        new("1.1.0", "15 Jun 2026", "SPT 4.0 legacy",
        [
            new("Changes", [
                "Bots upgrade their guns, armour, rigs, bags, headsets and ammo from what they find.",
                "Doors work properly, better multi-floor looting and patrols, player convergence back.",
            ]),
        ]),
        new("1.0.0", "4 Jun 2026", "SPT 4.0 legacy, first release",
        [
            new("What's in it", [
                "Long-term squad objectives (kills, loot value, quests) and five SAIN personality types.",
                "ORBIT's own looting with per-personality value limits and realistic timings.",
                "Smart extracts, and Raid Review support.",
            ]),
        ]),
    ];
}
