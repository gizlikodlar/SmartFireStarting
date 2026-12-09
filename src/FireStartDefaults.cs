using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using GearList = Il2CppSystem.Collections.Generic.List<Il2Cpp.GearItem>;

[assembly: MelonInfo(typeof(SmartFireStarting.SmartFireMod), "Smart Fire Starting", "1.0.2", "gizlikodlar")]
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
            internal Choice Starter;
            internal Choice Tinder;
            internal Choice Fuel;
            internal Choice Accelerant;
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

        private readonly record struct Choice(bool HasSlot, GearItem Item);

        private static void SetSelection(Panel_FireStart panel, Selection previous)
        {
            // A missing or empty native list has no slot to write. Leave its
            // empty UI state to the game and update the remaining categories.
            var starters = panel.m_StarterList;
            var tinder = panel.m_TinderList;
            var fuel = panel.m_FuelList;
            var accelerant = panel.m_AccelerantList;
            var starterRow = panel.m_SelectStarter;
            var tinderRow = panel.m_SelectTinder;
            var fuelRow = panel.m_SelectFuel;
            var accelerantRow = panel.m_SelectAccelerant;

            int starterIndex = Resolve(starters, previous?.Starter ?? default, () => BestStarterIndex(panel), allowEmpty: true);
            var fireSkill = GameManager.GetSkillFireStarting();
            int tinderIndex = Resolve(tinder, previous?.Tinder ?? default, () =>
                fireSkill && !fireSkill.TinderRequired()
                    ? EmptyIndex(tinder)
                    : BestIndex(panel, tinder, FireStartMaterialType.Tinder));
            int fuelIndex = Resolve(fuel, previous?.Fuel ?? default, () => BestIndex(panel, fuel, FireStartMaterialType.FuelSource));
            int accelerantIndex = Resolve(accelerant, previous?.Accelerant ?? default, () => EmptyIndex(accelerant));

            if (starterIndex >= 0 && starterRow)
            {
                panel.m_SelectedStarterIndex = starterIndex;
                starterRow.SetGearItem(panel.GetSelectedFireStarter());
            }
            if (tinderIndex >= 0 && tinderRow)
            {
                panel.m_SelectedTinderIndex = tinderIndex;
                tinderRow.SetGearItem(panel.GetSelectedTinder());
            }
            if (fuelIndex >= 0 && fuelRow)
            {
                panel.m_SelectedFuelIndex = fuelIndex;
                fuelRow.SetGearItem(panel.GetSelectedFuelSource());
            }
            if (accelerantIndex >= 0 && accelerantRow)
            {
                panel.m_SelectedAccelerantIndex = accelerantIndex;
                accelerantRow.SetGearItem(panel.GetSelectedAccelerant());
            }
            if (starterRow && tinderRow && fuelRow && accelerantRow &&
                starterIndex >= 0 && tinderIndex >= 0 && fuelIndex >= 0 && accelerantIndex >= 0)
                panel.RefreshLabels();
        }

        private static bool InRange(GearList items, int index) =>
            items != null && index >= 0 && index < items.Count;

        private static Choice AtIndex(GearList items, int index) =>
            InRange(items, index) ? new Choice(true, items[index]) : default;

        private static int Resolve(GearList items, Choice previous, System.Func<int> selectDefault, bool allowEmpty = false)
        {
            if (items == null || (!allowEmpty && items.Count == 0)) return -1;
            if (previous.HasSlot)
            {
                if (object.ReferenceEquals(previous.Item, null) && items.Count > 0) return EmptyIndex(items);
                for (int i = 0; i < items.Count; i++)
                    if (items[i] == previous.Item && items[i] && !items[i].IsWornOut()) return i;
            }
            int index = selectDefault();
            return InRange(items, index) ? index : -1;
        }

        private static int EmptyIndex(GearList items)
        {
            for (int i = 0; i < items.Count; i++)
                if (!items[i]) return i;

            if (items.Count == 0) return -1;
            // The native carousel represents None as a null entry.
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
            if (item.name?.StartsWith("GEAR_Book", System.StringComparison.Ordinal) == true) return 1;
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
