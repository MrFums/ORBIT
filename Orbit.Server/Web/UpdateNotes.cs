namespace Orbit.Server.Web;

/// <summary>SPT 5.0 port: patch notes shown on the Updates page. They ship inside the mod, so they show offline.</summary>
public static class UpdateNotes
{
    public sealed record Section(string Heading, string[] Items);

    public sealed record Note(string Version, string Date, string Title, Section[] Sections);

    public static readonly Note[] All =
    [
        new("4.0.0", "Unreleased", "SPT 5.0",
        [
            new("SPT 5.0", [
                "ORBIT ported to SPT 5.0 (game 1.3.5, BepInEx 6). Settings, presets and zones carry over.",
            ]),
            new("Padlocks (game 1.3)", [
                "Bots open padlocked doors only from the padlock side, as a player shooting the lock would. The far side stays shut and they route round.",
                "Padlocked loot crates are opened and looted.",
                "Works with ExpandedNavmesh, which keeps padlocked doorways open in the navmesh.",
            ]),
            new("Movement", [
                "Fixed bots on stairs and ramps being pulled back about 2 m and walking the same stretch again.",
            ]),
            new("Weapons", [
                "Bots on patrol reload a gun that is 70% loaded or less.",
            ]),
            new("Not working on 1.3.5 yet", [
                "Ghost looting: bots that loot stay awake (the game rewrote looting).",
                "Fika support: there is no Fika for SPT 5.0 yet.",
            ]),
        ]),
    ];
}
