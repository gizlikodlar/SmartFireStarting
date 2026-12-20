using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using GearList = Il2CppSystem.Collections.Generic.List<Il2Cpp.GearItem>;

[assembly: MelonInfo(typeof(SmartFireStarting.SmartFireMod), "Smart Fire Starting", "1.1.3", "gizlikodlar")]
[assembly: MelonGame("Hinterland", "TheLongDark")]
[assembly: MelonOptionalDependencies("ModSettings")]
[assembly: HarmonyDontPatchAll]

namespace SmartFireStarting
{
    public sealed class SmartFireMod : MelonMod
    {
        public override void OnInitializeMelon()
        {
            FireStartDefaults.Install(HarmonyInstance);
            foreach (var assembly in System.AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.GetName().Name != "ModSettings") continue;
                try { RegisterSettings(); }
                catch (System.Exception error) { LoggerInstance.Warning($"ModSettings registration failed: {error.Message}"); }
                break;
            }
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        private static void RegisterSettings() => DrawSettings = PrioritySettings.Register();

        private static System.Action DrawSettings;

        public override void OnGUI() => DrawSettings?.Invoke();
    }

    internal static class FireStartDefaults
    {
        private static Priorities active = Priorities.Default;
        private static bool opening;

        internal static void Install(HarmonyLib.Harmony harmony)
        {
            harmony.CreateClassProcessor(typeof(StartFire)).Patch();
            harmony.CreateClassProcessor(typeof(OpenPanel)).Patch();
            harmony.CreateClassProcessor(typeof(RebuildPanel)).Patch();
        }

        private sealed class Selection
        {
            internal Choice Starter;
            internal Choice Tinder;
            internal Choice Fuel;
            internal Choice Accelerant;
        }

        [HarmonyPatch(typeof(Panel_FireStart), nameof(Panel_FireStart.ShowStartFire), new[] { typeof(float), typeof(Il2CppSystem.Action) })]
        private static class StartFire
        {
            private static void Prefix() => opening = true;

            private static void Postfix(Panel_FireStart __instance)
            {
                if (!opening || !__instance.IsEnabled()) return;
                ActivatePriorities();
                SetSelection(__instance, null);
            }
        }

        [HarmonyPatch(typeof(Panel_FireStart), nameof(Panel_FireStart.Enable), new[] { typeof(bool) })]
        private static class OpenPanel
        {
            private static void Prefix(Panel_FireStart __instance, bool __0, out Selection __state) =>
                __state = __0 && !opening && __instance.IsEnabled() ? GetSelection(__instance) : null;

            private static void Postfix(Panel_FireStart __instance, bool __0, Selection __state)
            {
                if (!__0 || !__instance.IsEnabled()) return;
                if (__state == null) ActivatePriorities();
                SetSelection(__instance, __state);
            }
        }

        [HarmonyPatch(typeof(Panel_FireStart), nameof(Panel_FireStart.Refresh))]
        private static class RebuildPanel
        {
            private static void Prefix(Panel_FireStart __instance, out Selection __state) =>
                __state = !opening && __instance.IsEnabled() && __instance.m_FramesSinceEnabled > 0
                    ? GetSelection(__instance) : null;

            private static void Postfix(Panel_FireStart __instance, Selection __state)
            {
                if (!__instance.IsEnabled()) return;
                if (opening) ActivatePriorities();
                SetSelection(__instance, __state);
            }
        }

        private static void ActivatePriorities()
        {
            active = Priorities.Confirmed;
            opening = false;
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

            var previousStarter = previous?.Starter ?? default;
            if (previousStarter.Item && StarterRank(panel, previousStarter.Item) == int.MaxValue)
                previousStarter = default;
            int starterIndex = Resolve(starters, previousStarter, () => BestStarterIndex(panel), allowEmpty: true);
            var fireSkill = GameManager.GetSkillFireStarting();
            int tinderIndex = Resolve(tinder, previous?.Tinder ?? default, () =>
                fireSkill && !fireSkill.TinderRequired()
                    ? EmptyIndex(tinder)
                    : BestIndex(panel, tinder, FireStartMaterialType.Tinder));
            int fuelIndex = Resolve(fuel, previous?.Fuel ?? default, () => BestIndex(panel, fuel, FireStartMaterialType.FuelSource));
            int accelerantIndex = Resolve(accelerant, previous?.Accelerant ?? default, () =>
                BestIndex(panel, accelerant, FireStartMaterialType.Accelerant));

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
                    FireStartMaterialType.FireStarter => Priorities.Rank(active.Starters, StarterRank(panel, item)),
                    FireStartMaterialType.Tinder => TinderPriority(item.name),
                    FireStartMaterialType.FuelSource => FuelPriority(item),
                    _ => AccelerantPriority(panel, item)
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
            if (!held || !IsBurningStarter(held) ||
                !held.m_FireStarterItem || held.IsWornOut() ||
                !Panel_FireStart.FilterItem(held, FireStartMaterialType.FireStarter))
                return BestIndex(panel, items, FireStartMaterialType.FireStarter);

            int heldIndex = -1;
            for (int i = 0; i < items.Count; i++)
                if (items[i] == held) { heldIndex = i; break; }
            if (heldIndex < 0)
            {
                heldIndex = items.Count;
                items.Add(held);
            }
            int best = BestIndex(panel, items, FireStartMaterialType.FireStarter);
            return best >= 0 && items[best] && StarterRank(panel, items[best]) == StarterRank(panel, held)
                ? heldIndex : best;
        }

        private static bool IsBurningStarter(GearItem item) =>
            (item.m_TorchItem && item.m_TorchItem.IsBurning()) ||
            (item.m_FlareItem && item.m_FlareItem.IsBurning());

        private static int StarterRank(Panel_FireStart panel, GearItem item)
        {
            var flare = item.m_FlareItem;
            if (flare)
            {
                if (!flare.IsBurning()) return int.MaxValue;
                return item.name switch
                {
                    "GEAR_FlareA" => (int)Starter.BurningFlare,
                    "GEAR_BlueFlare" => (int)Starter.BurningMarineFlare,
                    _ => active.Starters.Length
                };
            }

            var torch = item.m_TorchItem;
            if (torch) return torch.IsBurning() ? (int)Starter.BurningTorch : int.MaxValue;

            var starter = item.m_FireStarterItem;
            if (starter && starter.m_RequiresSunLight)
                return panel.HasDirectSunlight() ? (int)Starter.MagnifyingLens : int.MaxValue;

            return item.name switch
            {
                "GEAR_MagnifyingLens" or "GEAR_MagnifyingGlass" => panel.HasDirectSunlight() ? (int)Starter.MagnifyingLens : int.MaxValue,
                "GEAR_WoodMatches" or "GEAR_Matches" => (int)Starter.WoodenMatches,
                "GEAR_MatchesCardboard" or "GEAR_CardboardMatches" or "GEAR_PackMatches" => (int)Starter.CardboardMatches,
                "GEAR_Firestriker" => (int)Starter.Firestriker,
                _ => active.Starters.Length
            };
        }

        private static int TinderPriority(string id)
        {
            int kind = TinderRank(id);
            return (active.Excluded & Exclusion.BirchBark) != 0 && kind == (int)Tinder.BirchBark
                ? int.MaxValue : Priorities.Rank(active.Tinder, kind);
        }

        private static int AccelerantPriority(Panel_FireStart panel, GearItem item)
        {
            int kind = AccelerantRank(panel, item);
            var exclusion = Priorities.AccelerantExclusion(kind);
            return exclusion == Exclusion.None || (active.Excluded & exclusion) != 0
                ? int.MaxValue : Priorities.Rank(active.Accelerants, kind);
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

        private static int AccelerantRank(Panel_FireStart panel, GearItem item)
        {
            // The game creates carousel proxies for lantern fuel and gunpowder.
            if (item == panel.m_KeroseneGearItem) return (int)AccelerantSupply.LampOil;
            if (item == panel.m_GunpowderGearItem) return (int)AccelerantSupply.Gunpowder;
            return item.name switch
            {
                "GEAR_Accelerant" or "GEAR_AccelerantKerosene" => (int)AccelerantSupply.Accelerant,
                "GEAR_AccelerantGunpowder" => (int)AccelerantSupply.Gunpowder,
                _ => 3
            };
        }

        private static int FuelPriority(GearItem item)
        {
            int kind = FuelRank(item);
            return (active.Excluded & Priorities.FuelExclusion(kind)) != 0
                ? int.MaxValue : Priorities.Rank(active.Fuel, kind);
        }

        private static int FuelRank(GearItem item)
        {
            var research = item.m_ResearchItem;
            if (research) return (int)(research.IsResearchComplete() ? Fuel.FullyReadResearchBook : Fuel.UnfinishedResearchBook);
            if (item.name?.StartsWith("GEAR_Book", System.StringComparison.Ordinal) == true) return 1;
            return item.name switch
            {
                "GEAR_Stick" => 2,
                "GEAR_ReclaimedWoodB" => 3,
                "GEAR_Softwood" => 4,
                "GEAR_Hardwood" => 5,
                "GEAR_Torch" => (int)Fuel.Torch,
                _ => (int)Fuel.UnfinishedResearchBook + 1
            };
        }
    }
}
