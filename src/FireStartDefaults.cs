using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using GearList = Il2CppSystem.Collections.Generic.List<Il2Cpp.GearItem>;

[assembly: MelonInfo(typeof(SmartFireStarting.SmartFireMod), "Smart Fire Starting", "1.0.1", "gizlikodlar")]
[assembly: MelonGame("Hinterland", "TheLongDark")]

namespace SmartFireStarting
{
    public sealed class SmartFireMod : MelonMod
    {
        public override void OnInitializeMelon() => HarmonyInstance.PatchAll(typeof(SmartFireMod).Assembly);
    }

    internal static class FireStartDefaults
    {
        private sealed class Selection
        {
            internal GearItem Starter;
            internal GearItem Tinder;
            internal GearItem Fuel;
            internal GearItem Accelerant;
        }

        [HarmonyPatch(typeof(Panel_FireStart), nameof(Panel_FireStart.Enable), new[] { typeof(bool) })]
        private static class OpenPanel
        {
            private static void Prefix(Panel_FireStart __instance, bool __0, out Selection __state) =>
                __state = __0 && __instance.IsEnabled() ? GetSelection(__instance) : null;

            private static void Postfix(Panel_FireStart __instance, bool __0, Selection __state)
            {
                if (__0 && __instance.IsEnabled()) SetSelection(__instance, __state);
            }
        }

        [HarmonyPatch(typeof(Panel_FireStart), nameof(Panel_FireStart.Refresh))]
        private static class RebuildPanel
        {
            private static void Prefix(Panel_FireStart __instance, out Selection __state) =>
                __state = __instance.IsEnabled() && __instance.m_FramesSinceEnabled > 0
                    ? GetSelection(__instance) : null;

            private static void Postfix(Panel_FireStart __instance, Selection __state)
            {
                if (__instance.IsEnabled()) SetSelection(__instance, __state);
            }
        }

        private static Selection GetSelection(Panel_FireStart panel)
        {
            return new Selection
            {
                Starter = AtIndex(panel.m_StarterList, panel.m_SelectedStarterIndex),
                Tinder = AtIndex(panel.m_TinderList, panel.m_SelectedTinderIndex),
                Fuel = AtIndex(panel.m_FuelList, panel.m_SelectedFuelIndex),
                Accelerant = AtIndex(panel.m_AccelerantList, panel.m_SelectedAccelerantIndex)
            };
        }

        private static void SetSelection(Panel_FireStart panel, Selection previous)
        {
            if (previous == null)
            {
                panel.m_SelectedStarterIndex = BestStarterIndex(panel);
                var fireSkill = GameManager.GetSkillFireStarting();
                panel.m_SelectedTinderIndex = fireSkill && !fireSkill.TinderRequired()
                    ? EmptyIndex(panel.m_TinderList)
                    : BestIndex(panel, panel.m_TinderList, FireStartMaterialType.Tinder);
                panel.m_SelectedFuelIndex = BestIndex(panel, panel.m_FuelList, FireStartMaterialType.FuelSource);
                panel.m_SelectedAccelerantIndex = EmptyIndex(panel.m_AccelerantList);
            }
            else
            {
                // The game can rebuild its carousels on a redundant Enable call.
                panel.m_SelectedStarterIndex = RestoreIndex(panel.m_StarterList, previous.Starter, panel.m_SelectedStarterIndex);
                panel.m_SelectedTinderIndex = RestoreIndex(panel.m_TinderList, previous.Tinder, panel.m_SelectedTinderIndex);
                panel.m_SelectedFuelIndex = RestoreIndex(panel.m_FuelList, previous.Fuel, panel.m_SelectedFuelIndex);
                panel.m_SelectedAccelerantIndex = RestoreIndex(panel.m_AccelerantList, previous.Accelerant, panel.m_SelectedAccelerantIndex);
            }

            panel.m_SelectStarter.SetGearItem(panel.GetSelectedFireStarter());
            panel.m_SelectTinder.SetGearItem(panel.GetSelectedTinder());
            panel.m_SelectFuel.SetGearItem(panel.GetSelectedFuelSource());
            panel.m_SelectAccelerant.SetGearItem(panel.GetSelectedAccelerant());
            panel.RefreshLabels();
        }

        private static GearItem AtIndex(GearList items, int index) =>
            index >= 0 && index < items.Count ? items[index] : null;

        private static int RestoreIndex(GearList items, GearItem selection, int fallback)
        {
            if (!selection) return EmptyIndex(items);
            for (int i = 0; i < items.Count; i++)
                if (items[i] == selection) return i;
            return fallback;
        }

        private static int EmptyIndex(GearList items)
        {
            for (int i = 0; i < items.Count; i++)
                if (!items[i]) return i;

            // Keep the native carousel entries available and give it a blank selection.
            if (items.Count == 0) return 0;
            items.Add(null);
            return items.Count - 1;
        }

        private static int BestIndex(Panel_FireStart panel, GearList items, FireStartMaterialType type)
        {
            int best = -1;
            int bestRank = int.MaxValue;
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                if (!item || item.IsWornOut() || !Panel_FireStart.FilterItem(item, type)) continue;

                int rank = type switch
                {
                    FireStartMaterialType.FireStarter => StarterRank(panel, item),
                    FireStartMaterialType.Tinder => TinderRank(item.name),
                    _ => FuelRank(item)
                };
                if (rank >= bestRank) continue;
                best = i;
                bestRank = rank;
            }
            return best >= 0 ? best : EmptyIndex(items);
        }

        private static int BestStarterIndex(Panel_FireStart panel)
        {
            var items = panel.m_StarterList;
            var player = GameManager.GetPlayerManagerComponent();
            var held = player ? player.m_ItemInHands : null;
            if (held && held.m_TorchItem && held.m_TorchItem.IsBurning() &&
                held.m_FireStarterItem && !held.IsWornOut() &&
                Panel_FireStart.FilterItem(held, FireStartMaterialType.FireStarter))
            {
                for (int i = 0; i < items.Count; i++)
                    if (items[i] == held) return i;
                items.Add(held);
                return items.Count - 1;
            }
            return BestIndex(panel, items, FireStartMaterialType.FireStarter);
        }

        private static int StarterRank(Panel_FireStart panel, GearItem item)
        {
            var torch = item.m_TorchItem;
            if (torch) return torch.IsBurning() ? 0 : int.MaxValue;

            var starter = item.m_FireStarterItem;
            if (starter && starter.m_RequiresSunLight)
                return panel.HasDirectSunlight() ? 1 : int.MaxValue;

            return item.name switch
            {
                "GEAR_MagnifyingLens" or "GEAR_MagnifyingGlass" => panel.HasDirectSunlight() ? 1 : int.MaxValue,
                "GEAR_WoodMatches" or "GEAR_Matches" => 2,
                "GEAR_MatchesCardboard" or "GEAR_CardboardMatches" or "GEAR_PackMatches" => 3,
                "GEAR_Firestriker" => 4,
                _ => 5
            };
        }

        private static int TinderRank(string id) => id switch
        {
            "GEAR_Tinder" => 0,
            "GEAR_Newsprint" or "GEAR_NewsprintA" => 1,
            "GEAR_NewsprintRoll" => 2,
            "GEAR_CattailTinder" => 3,
            "GEAR_BarkTinder" => 4,
            _ => 5
        };

        private static int FuelRank(GearItem item)
        {
            var research = item.m_ResearchItem;
            if (research) return research.IsResearchComplete() ? 0 : int.MaxValue;
            if (item.name.StartsWith("GEAR_Book", System.StringComparison.Ordinal)) return 1;
            return item.name switch
            {
                "GEAR_Stick" => 2,
                "GEAR_ReclaimedWoodB" => 3,
                "GEAR_Softwood" => 4,
                "GEAR_Hardwood" => 5,
                _ => 6
            };
        }
    }
}
