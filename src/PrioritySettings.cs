using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using ModSettings;
using Il2Cpp;
using UnityEngine;

namespace SmartFireStarting
{
    internal sealed class PrioritySettings : JsonModSettings
    {
        [Name("Starter1")] public Starter Starter1 = Starter.BurningTorch;
        [Name("Starter2")] public Starter Starter2 = Starter.MagnifyingLens;
        [Name("Starter3")] public Starter Starter3 = Starter.Firestriker;
        [Name("Starter4")] public Starter Starter4 = Starter.WoodenMatches;
        [Name("Starter5")] public Starter Starter5 = Starter.CardboardMatches;
        // Missing slots identify configurations saved before flares were supported.
        [Name("Starter6")] public Starter Starter6 = (Starter)(-1);
        [Name("Starter7")] public Starter Starter7 = (Starter)(-1);

        [Name("Tinder1")] public Tinder Tinder1 = Tinder.TinderPlug;
        [Name("Tinder2")] public Tinder Tinder2 = Tinder.Newsprint;
        [Name("Tinder3")] public Tinder Tinder3 = Tinder.NewsprintRoll;
        [Name("Tinder4")] public Tinder Tinder4 = Tinder.CatTailHead;
        [Name("Tinder5")] public Tinder Tinder5 = Tinder.BirchBark;

        [Name("Fuel1")] public Fuel Fuel1 = Fuel.FullyReadResearchBook;
        [Name("Fuel2")] public Fuel Fuel2 = Fuel.OrdinaryBook;
        [Name("Fuel3")] public Fuel Fuel3 = Fuel.Stick;
        [Name("Fuel4")] public Fuel Fuel4 = Fuel.ReclaimedWood;
        [Name("Fuel5")] public Fuel Fuel5 = Fuel.CedarFirewood;
        [Name("Fuel6")] public Fuel Fuel6 = Fuel.FirFirewood;
        [Name("Fuel7")] public Fuel Fuel7 = Fuel.Torch;
        [Name("Fuel8")] public Fuel Fuel8 = Fuel.UnfinishedResearchBook;


        [Name("Accelerant1")] public AccelerantSupply Accelerant1 = AccelerantSupply.Accelerant;
        [Name("Accelerant2")] public AccelerantSupply Accelerant2 = AccelerantSupply.Gunpowder;
        [Name("Accelerant3")] public AccelerantSupply Accelerant3 = AccelerantSupply.LampOil;

        [Name("ExcludeBirchBark")] public bool ExcludeBirchBark = true;
        [Name("ExcludeAccelerant")] public bool ExcludeAccelerant = true;
        [Name("ExcludeGunpowder")] public bool ExcludeGunpowder = true;
        [Name("ExcludeLampOil")] public bool ExcludeLampOil = true;
        [Name("ExcludeTorch")] public bool ExcludeTorch = true;
        [Name("ExcludeUnfinishedResearchBook")] public bool ExcludeUnfinishedResearchBook = true;

        [Name("Reset")] public ResetMode Reset = ResetMode.KeepCurrent;

        [Name("ExcludeFullyReadResearchBook")] public bool ExcludeFullyReadResearchBook = false;

        private static readonly FieldInfo[] Starters = Slots("Starter", 7);
        private static readonly FieldInfo[] Tinders = Slots("Tinder", 5);
        private static readonly FieldInfo[] Fuels = Slots("Fuel", 8);

        private static readonly FieldInfo[] Accelerants = Slots("Accelerant", 3);

        private PriorityEditor editor;
        private GUIStyle launcherStyle;

        private PrioritySettings() : base("SmartFireStarting.json") { }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static Action Register()
        {
            var settings = new PrioritySettings();

            settings.LoadConfirmed();
            foreach (var slots in new[] { Starters, Tinders, Fuels, Accelerants })
                foreach (var field in slots)
                    settings.SetFieldVisible(field.Name, false);
            settings.SetFieldVisible(nameof(Reset), false);
            settings.SetFieldVisible(nameof(ExcludeBirchBark), false);
            settings.SetFieldVisible(nameof(ExcludeAccelerant), false);
            settings.SetFieldVisible(nameof(ExcludeGunpowder), false);
            settings.SetFieldVisible(nameof(ExcludeLampOil), false);
            settings.SetFieldVisible(nameof(ExcludeTorch), false);
            settings.SetFieldVisible(nameof(ExcludeUnfinishedResearchBook), false);
            settings.SetFieldVisible(nameof(ExcludeFullyReadResearchBook), false);
            settings.AddToModSettings("Smart Fire Starting");
            return settings.Draw;
        }

        private void Open()
        {
            if (editor != null) return;
            editor = new PriorityEditor(
                ReadStarterOrder(false),
                ReadOrder<Tinder>(Tinders, false),
                ReadOrder<Fuel>(Fuels, false),
                ReadOrder<AccelerantSupply>(Accelerants, false),
                ReadExclusions(), ConfirmEditor, CloseEditor);
        }

        private void Draw()
        {
            var options = InterfaceManager.GetPanel<Panel_OptionsMenu>();
            bool visible = options && options.IsEnabled() && IsVisible() &&
                GameObject.Find("Mod settings grid (Smart Fire Starting)");
            if (!visible)
            {
                CloseEditor();
                return;
            }
            if (editor != null)
            {
                editor.Draw();
                return;
            }

            var oldDepth = GUI.depth;
            GUI.depth = -500;
            try
            {
                float width = Mathf.Clamp(Screen.width * .16f, 140f, 420f);
                var button = new Rect(Screen.width * .424f - width / 2f, Screen.height * .21f,
                    width, Mathf.Clamp(Screen.height * .055f, 34f, 92f));
                launcherStyle ??= new GUIStyle(GUI.skin.button);
                launcherStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height / 56f), 14, 38);
                if (GUI.Button(button, "Open Editor", launcherStyle)) Open();
            }
            finally { GUI.depth = oldDepth; }
        }

        private void ConfirmEditor(PriorityEditor draft)
        {
            WriteOrder(Starters, draft.Starters);
            WriteOrder(Tinders, draft.Tinders);
            WriteOrder(Fuels, draft.Fuels);
            WriteOrder(Accelerants, draft.Accelerants);
            WriteExclusions(draft.Excluded);
            Reset = ResetMode.KeepCurrent;

            Save();
            Reload();
            LoadConfirmed();
            CloseEditor();
        }

        private void CloseEditor()
        {
            if (editor == null) return;
            editor.Dispose();
            editor = null;

            if (IsVisible()) RefreshGUI();
        }

        private void LoadConfirmed()
        {
            bool reset = Reset == ResetMode.RestoreDefaults;
            var starters = ReadStarterOrder(reset);
            var tinder = ReadOrder<Tinder>(Tinders, reset);
            var fuel = ReadOrder<Fuel>(Fuels, reset);
            var accelerants = ReadOrder<AccelerantSupply>(Accelerants, reset);
            Reset = ResetMode.KeepCurrent;
            if (reset) WriteExclusions(Exclusion.Defaults);
            Priorities.Confirmed = new Priorities(starters, tinder, fuel, accelerants, ReadExclusions());
        }

        private Exclusion ReadExclusions() =>
            (ExcludeBirchBark ? Exclusion.BirchBark : Exclusion.None) |
            (ExcludeAccelerant ? Exclusion.Accelerant : Exclusion.None) |
            (ExcludeGunpowder ? Exclusion.Gunpowder : Exclusion.None) |
            (ExcludeLampOil ? Exclusion.LampOil : Exclusion.None) |
            (ExcludeTorch ? Exclusion.Torch : Exclusion.None) |
            (ExcludeUnfinishedResearchBook ? Exclusion.UnfinishedResearchBook : Exclusion.None) |
            (ExcludeFullyReadResearchBook ? Exclusion.FullyReadResearchBook : Exclusion.None);

        private void WriteExclusions(Exclusion exclusions)
        {
            ExcludeBirchBark = (exclusions & Exclusion.BirchBark) != 0;
            ExcludeAccelerant = (exclusions & Exclusion.Accelerant) != 0;
            ExcludeGunpowder = (exclusions & Exclusion.Gunpowder) != 0;
            ExcludeLampOil = (exclusions & Exclusion.LampOil) != 0;
            ExcludeTorch = (exclusions & Exclusion.Torch) != 0;
            ExcludeUnfinishedResearchBook = (exclusions & Exclusion.UnfinishedResearchBook) != 0;
            ExcludeFullyReadResearchBook = (exclusions & Exclusion.FullyReadResearchBook) != 0;
        }

        private void WriteOrder<T>(FieldInfo[] slots, T[] order)
        {
            for (int i = 0; i < slots.Length; i++) slots[i].SetValue(this, order[i]);
        }

        private Starter[] ReadStarterOrder(bool reset)
        {
            if (reset)
            {
                var defaults = Priorities.DefaultStarterOrder();
                WriteOrder(Starters, defaults);
                return defaults;
            }

            bool legacy = Starter6 == (Starter)(-1) && Starter7 == (Starter)(-1);
            var order = ReadOrder<Starter>(Starters, false);
            if (!legacy) return order;

            // Preserve the existing five priorities and insert the new lit
            // sources immediately after the player's burning-torch priority.
            var migrated = new List<Starter>(order);
            migrated.Remove(Starter.BurningFlare);
            migrated.Remove(Starter.BurningMarineFlare);
            // Apply the revised defaults to installations still using the old
            // default order. Explicitly reordered priorities keep their order.
            if (migrated[0] == Starter.BurningTorch && migrated[1] == Starter.MagnifyingLens &&
                migrated[2] == Starter.WoodenMatches && migrated[3] == Starter.CardboardMatches &&
                migrated[4] == Starter.Firestriker)
            {
                order = Priorities.DefaultStarterOrder();
                WriteOrder(Starters, order);
                return order;
            }
            int insertion = migrated.IndexOf(Starter.BurningTorch) + 1;
            migrated.Insert(insertion, Starter.BurningFlare);
            migrated.Insert(insertion + 1, Starter.BurningMarineFlare);
            order = migrated.ToArray();
            WriteOrder(Starters, order);
            return order;
        }

        private T[] ReadOrder<T>(FieldInfo[] slots, bool reset) where T : struct, Enum
        {
            var defaults = Enum.GetValues<T>();
            var order = new T[slots.Length];
            int used = 0;
            for (int i = 0; i < slots.Length; i++)
            {
                var value = reset ? defaults[i] : (T)slots[i].GetValue(this);
                int id = Convert.ToInt32(value);
                if ((uint)id >= (uint)defaults.Length || (used & (1 << id)) != 0)
                {
                    id = 0;
                    while ((used & (1 << id)) != 0) id++;
                    value = defaults[id];
                }
                order[i] = value;
                used |= 1 << id;
                slots[i].SetValue(this, value);
            }
            return order;
        }

        private static FieldInfo[] Slots(string prefix, int length)
        {
            var fields = new FieldInfo[length];
            for (int i = 0; i < length; i++)
                fields[i] = typeof(PrioritySettings).GetField(prefix + (i + 1));
            return fields;
        }
    }
}
