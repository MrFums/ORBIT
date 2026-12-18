using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Orbit.Core;
using Orbit.Entities;
using Orbit.Looting.WeaponSwap;
using Orbit.Tasks.Actions;

namespace Orbit.Looting;

public partial class OrbitLootHandler
{
    // SPT 5.0: keyed by the native object (two wrappers of one item are one entry)
    private readonly Dictionary<Item, EquipmentSlot?> _inspected = new(Orbit.Helpers.GameKeyComparer.Instance);
    private readonly HashSet<int> _eligibleFollowers = new();
    internal bool ReviewedCorpse { get; private set; }
    internal bool HasCorpseRemainderFor(Agent member) => member != null && _eligibleFollowers.Contains(member.Id);

    // Check only revealed items, after the last transfer. Never inspect a hidden pocket
    // or roll a teammate's loot dice as a side effect of planning.
    private async Task ReviewCorpseRemainder(CancellationToken ct)
    {
        var owner = _currentSourceRoot?.Owner;
        if (owner == null) return;
        var self = OrbitSingleton<BotRoster>.Instance?.GetAgent(_bot);
        if (self?.Squad == null || self.Squad.Members.Count < 2 || IsBotScav(_bot)) return;
        var squad = self.Squad;
        var members = squad.Members.ToArray();
        foreach (var member in members)
        {
            if (member == self || member?.Bot == null || member.Bot.IsDead) continue;
            var inventory = member.Bot.GetPlayer?.InventoryController;
            if (inventory?.Inventory?.Equipment == null) continue;
            var threshold = LootContainerAction.GetOrResolveAgentMiniLootThreshold(member);
            foreach (var entry in _inspected)
            {
                await LootWorkBudget.Checkpoint(ct);
                CheckSession(ct);
                if (member.Bot == null || member.Bot.IsDead || member.Squad != squad) break;
                var item = entry.Key;
                if (item?.CurrentAddress == null || !Orbit.Helpers.Same.Ref(item.Owner, owner)) continue;
                if (!UsefulRemainder(member, inventory, item, entry.Value, threshold)) continue;
                _eligibleFollowers.Add(member.Id);
                break;
            }
        }
        ReviewedCorpse = self.Squad == squad && Orbit.Helpers.Same.Ref(_currentSourceRoot?.Owner, owner);
    }

    private bool UsefulRemainder(Agent member, InventoryController inventory, Item item, EquipmentSlot? slot, float threshold)
    {
        var bot = member.Bot;
        // SPT 5.0: game items are interop wrappers; type checks use TryCast (`is`/`as` miss subtypes)
        if (item.TryCast<Weapon>() is { } weapon)
            return WeaponSwapper.WouldSwap(bot, weapon, _currentSourceRoot, null, member.IsDormant).WouldSwap;
        if (slot.HasValue)
            return slot.Value switch
            {
                EquipmentSlot.ArmorVest or EquipmentSlot.Headwear => ArmorSwapper.WouldSwap(bot, item, slot.Value).WouldSwap,
                EquipmentSlot.TacticalVest => RigSwapper.WouldSwap(bot, item).WouldSwap,
                EquipmentSlot.Backpack => BackpackSwapper.WouldSwap(bot, item).WouldSwap,
                EquipmentSlot.Earpiece => HeadsetSwapper.WouldSwap(bot, item).WouldSwap,
                _ => false
            };

        bool wanted = ItemPriceLookup.GetPricePerSlot(item) >= threshold || IsValueGateBypass(item, out _);
        if (!wanted && item.TryCast<Meds>() is { } kit)
            wanted = (_medicalReserve ??= new MedicalLootReserve()).Needed(inventory, kit, out _) != null;
        if (!wanted && (item.TryCast<Magazine>() != null || item.TryCast<Ammo>() != null))
        {
            foreach (var position in CorpseLoadout)
            {
                if (inventory.Inventory.Equipment.GetSlot(position)?.ContainedItem?.TryCast<Weapon>() is not { } held) continue;
                if (item.TryCast<Magazine>() is { } mag && held.GetMagazineSlot() != null && MagazineCompatibility.Fits(held, mag) ||
                    item.TryCast<Ammo>() is { } ammo && string.Equals(held.AmmoCaliber, ammo.Caliber, System.StringComparison.OrdinalIgnoreCase))
                {
                    wanted = true;
                    break;
                }
            }
        }
        return wanted && RaidLootPlacement.Find(item, inventory).Succeeded;
    }

    private static readonly EquipmentSlot[] CorpseLoadout =
        { EquipmentSlot.FirstPrimaryWeapon, EquipmentSlot.SecondPrimaryWeapon, EquipmentSlot.Holster };
}
