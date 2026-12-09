using System;
using Il2Cpp;
using MelonLoader;

[assembly: MelonInfo(typeof(SmartFireTestKit.TestKitMod), "Smart Fire Test Kit", "1.0.0", "gizlikodlar")]
[assembly: MelonGame("Hinterland", "TheLongDark")]

namespace SmartFireTestKit
{
    public sealed class TestKitMod : MelonMod
    {
        private static readonly (string Id, int Count)[] Materials =
        {
            ("GEAR_Torch", 3), ("GEAR_MagnifyingLens", 2), ("GEAR_WoodMatches", 3),
            ("GEAR_PackMatches", 3), ("GEAR_Firestriker", 2),
            ("GEAR_Tinder", 5), ("GEAR_Newsprint", 5), ("GEAR_NewsprintRoll", 5),
            ("GEAR_CattailTinder", 5), ("GEAR_BarkTinder", 5),
            ("GEAR_BookA", 3), ("GEAR_Stick", 6), ("GEAR_ReclaimedWoodB", 4),
            ("GEAR_Softwood", 4), ("GEAR_Hardwood", 4), ("GEAR_Coal", 4),
            ("GEAR_AccelerantKerosene", 3), ("GEAR_AccelerantGunpowder", 3)
        };

        public override void OnInitializeMelon() =>
            uConsole.RegisterCommand("smartfire_testkit", "Add fire-starting test supplies to the current inventory.", new Action(GiveKit));

        private void GiveKit()
        {
            if (InterfaceManager.IsMainMenuEnabled() || InterfaceManager.IsPanelLoadingEnabledOrLoading())
            {
                LoggerInstance.Warning("Open a playable save before using smartfire_testkit.");
                return;
            }
            var player = GameManager.GetPlayerManagerComponent();
            if (!player || !GameManager.GetInventoryComponent()) return;

            int added = 0;
            foreach (var (id, count) in Materials)
                for (int i = 0; i < count; i++)
                    if (Give(player, id)) added++;

            if (Give(player, "GEAR_BookFireStarting", BookState.Read)) added++;
            if (Give(player, "GEAR_BookArchery", BookState.Partial)) added++;
            if (Give(player, "GEAR_BookCooking", BookState.Unread)) added++;
            LoggerInstance.Msg($"smartfire_testkit added {added} items or packages. Equip and light one torch to test the burning-torch priority.");
        }

        private enum BookState { Unread, Partial, Read }

        private bool Give(PlayerManager player, string id, BookState state = BookState.Unread)
        {
            try
            {
                var item = GearItem.InstantiateGearItem(id);
                if (!item)
                {
                    LoggerInstance.Warning($"Test item unavailable: {id}");
                    return false;
                }

                item.SkipSpawnChanceRollInitialDecayAndAutoEvolve();
                item.SetNormalizedHP(1f, false);
                var received = player.AddItemToPlayerInventory(item, false, false);
                if (!received) return false;

                var research = received.m_ResearchItem;
                if (research && state == BookState.Read) research.MarkAsRead();
                if (research && state == BookState.Partial) research.Read(1f);
                return true;
            }
            catch (Exception error)
            {
                LoggerInstance.Warning($"Could not add {id}: {error.Message}");
                return false;
            }
        }
    }
}
