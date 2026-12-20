using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppTLD.AddressableAssets;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace SmartFireStarting
{
    internal sealed class PriorityEditor : IDisposable
    {
        private static readonly string[] StarterNames = { "Burning Torch", "Magnifying Lens", "Wooden Matches", "Cardboard Matches", "Firestriker", "Burning Flare", "Burning Marine Flare" };
        private static readonly string[] TinderNames = { "Tinder Plug", "Newsprint", "Newsprint Roll", "Cat Tail Head", "Birch Bark" };
        private static readonly string[] FuelNames = { "Research Book", "Ordinary Book", "Stick", "Reclaimed Wood", "Cedar Firewood", "Fir Firewood", "Torch", "Research Book" };
        private static readonly string[] StarterIds = { "GEAR_Torch", "GEAR_MagnifyingLens", "GEAR_WoodMatches", "GEAR_PackMatches", "GEAR_Firestriker", "GEAR_FlareA", "GEAR_BlueFlare" };
        private static readonly string[] TinderIds = { "GEAR_Tinder", "GEAR_Newsprint", "GEAR_NewsprintRoll", "GEAR_CattailTinder", "GEAR_BarkTinder" };
        private static readonly string[] FuelIds = { "GEAR_BookFireStarting", "GEAR_BookA", "GEAR_Stick", "GEAR_ReclaimedWoodB", "GEAR_Softwood", "GEAR_Hardwood", "GEAR_Torch", "GEAR_BookFireStarting" };

        private static readonly string[] AccelerantNames = { "Accelerant", "Gunpowder", "Lamp Oil" };
        private static readonly string[] AccelerantIds = { "GEAR_Accelerant", "GEAR_AccelerantGunpowder", "GEAR_LampFuel" };

        private readonly Action<PriorityEditor> confirm;
        private readonly Action cancel;
        private readonly Dictionary<string, AsyncOperationHandle<GameObject>> icons = new();
        private readonly List<UICamera> mouseCameras = new();
        private readonly Dictionary<(int, bool), GUIStyle> labelStyles = new();

        internal Starter[] Starters { get; private set; }
        internal Tinder[] Tinders { get; private set; }
        internal Fuel[] Fuels { get; private set; }
        internal AccelerantSupply[] Accelerants { get; private set; }
        internal Exclusion Excluded { get; private set; }

        internal PriorityEditor(Starter[] starters, Tinder[] tinders, Fuel[] fuels, AccelerantSupply[] accelerants, Exclusion excluded,
            Action<PriorityEditor> confirm, Action cancel)
        {
            Starters = starters;
            Tinders = tinders;
            Fuels = fuels;
            Accelerants = accelerants;
            Excluded = excluded;
            this.confirm = confirm;
            this.cancel = cancel;
            foreach (var ids in new[] { StarterIds, TinderIds, FuelIds, AccelerantIds })
                foreach (string id in ids)
                    if (!icons.ContainsKey(id)) icons[id] = AssetHelper.SafeLoadAssetAsync<GameObject>(id, false);
            foreach (var camera in UnityEngine.Object.FindObjectsByType<UICamera>(FindObjectsSortMode.None))
            {
                if (!camera || !camera.useMouse) continue;
                mouseCameras.Add(camera);
                camera.useMouse = false;
            }
        }

        internal static void Move<T>(T[] order, int from, int to)
        {
            if ((uint)from >= (uint)order.Length || (uint)to >= (uint)order.Length) return;
            (order[from], order[to]) = (order[to], order[from]);
        }

        internal void PreviewDefaults()
        {
            Starters = Priorities.DefaultStarterOrder();
            Tinders = Enum.GetValues<Tinder>();
            Fuels = Enum.GetValues<Fuel>();
            Accelerants = Enum.GetValues<AccelerantSupply>();
            Excluded = Exclusion.Defaults;
        }

        internal void Draw()
        {
            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
            {
                Event.current.Use();
                cancel();
                return;
            }

            var oldMatrix = GUI.matrix;
            var oldColor = GUI.color;
            int oldDepth = GUI.depth;
            bool isEnabled = GUI.enabled;
            GUI.depth = -500;
            try
            {
                Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0, 0, 0, .83f));
                float scale = Mathf.Min(Screen.width / 1530f, Screen.height / 655f);
                GUI.matrix = Matrix4x4.TRS(
                    new Vector3((Screen.width - 1480f * scale) / 2, (Screen.height - 580f * scale) / 2, 0),
                    Quaternion.identity, new Vector3(scale, scale, 1));
                Fill(new Rect(0, 0, 1480, 580), new Color(.08f, .11f, .12f, 1));
                Text(new Rect(26, 16, 925, 38), "Smart Fire Starting", 26, true);
                Text(new Rect(27, 59, 1050, 25), "Use the arrows to change which available supplies are selected first.", 15);

                DrawList(24, "Fire Starter", Starters, StarterNames, StarterIds);
                DrawList(385, "Tinder", Tinders, TinderNames, TinderIds,
                    item => item == (int)Tinder.BirchBark ? Exclusion.BirchBark : Exclusion.None);
                DrawList(746, "Fuel", Fuels, FuelNames, FuelIds,
                    Priorities.FuelExclusion, ResearchStatus);
                DrawList(1107, "Accelerant", Accelerants, AccelerantNames, AccelerantIds, Priorities.AccelerantExclusion);

                if (GUI.Button(new Rect(24, 530, 178, 34), "Reset to Defaults")) PreviewDefaults();
                if (GUI.Button(new Rect(1216, 530, 112, 34), "Cancel")) cancel();
                else if (GUI.Button(new Rect(1341, 530, 115, 34), "Confirm")) confirm(this);
            }
            finally
            {
                GUI.matrix = oldMatrix;
                GUI.color = oldColor;
                GUI.depth = oldDepth;
                GUI.enabled = isEnabled;
            }
        }

        private void DrawList<T>(int x, string title, T[] order, string[] labels, string[] ids,
            Func<int, Exclusion> exclusionFor = null,
            Func<int, (string Label, Color Color)> statusFor = null) where T : struct, Enum
        {
            if (title != null) Text(new Rect(x + 9, 95, 329, 28), title, 18, true);
            var previousColor = GUI.color;
            for (int row = 0; row < order.Length; row++)
            {
                int y = 128 + row * 48;
                int item = Convert.ToInt32(order[row]);
                var exclusion = exclusionFor?.Invoke(item) ?? Exclusion.None;
                bool canToggle = exclusion != Exclusion.None;
                bool excluded = canToggle && (Excluded & exclusion) != 0;
                GUI.color = excluded ? new Color(.86f, .86f, .86f, .74f) : previousColor;
                Fill(new Rect(x, y, 350, 43), new Color(.14f, .18f, .19f, 1));
                Text(new Rect(x + 10, y, 23, 43), (row + 1).ToString(), 13);
                var icon = Icon(ids[item]);
                if (icon) GUI.DrawTexture(new Rect(x + 35, y + 4, 35, 35), icon, ScaleMode.ScaleToFit);
                var status = statusFor?.Invoke(item) ?? default;
                Text(new Rect(x + 77, y, canToggle ? 111 : 191, status.Label == null ? 43 : 22), labels[item], 14);
                if (status.Label != null)
                {
                    var rowColor = GUI.color;
                    GUI.color = status.Color;
                    Text(new Rect(x + 77, y + 20, 190, 20), status.Label, 12);
                    GUI.color = rowColor;
                }
                if (canToggle)
                {
                    GUI.color = previousColor;
                    if (GUI.Toggle(new Rect(x + 191, y + (status.Label == null ? 8 : 0), 76, 26), excluded,
                        new GUIContent("Exclude", "Skip this item in automatic selection")) != excluded)
                        Excluded ^= exclusion;
                }

                GUI.enabled = row > 0;
                bool up = GUI.Button(new Rect(x + 270, y + 7, 33, 29), "\u25B2");
                GUI.enabled = row + 1 < order.Length;
                bool down = GUI.Button(new Rect(x + 310, y + 7, 33, 29), "\u25BC");
                GUI.enabled = true;
                if (up || down)
                {
                    Move(order, row, row + (up ? -1 : 1));
                    break;
                }
            }
            GUI.color = previousColor;
        }

        private static (string Label, Color Color) ResearchStatus(int item) => (Fuel)item switch
        {
            Fuel.FullyReadResearchBook => ("Fully Read", new Color(.62f, .86f, .65f)),
            Fuel.UnfinishedResearchBook => ("Unread / Partially Read", new Color(1f, .68f, .40f)),
            _ => default
        };

        private Texture Icon(string id)
        {
            var handle = icons[id];
            if (!handle.IsValid() || !handle.IsDone || handle.Status != AsyncOperationStatus.Succeeded || !handle.Result) return null;
            var gear = handle.Result.GetComponent<GearItem>();
            return gear ? gear.GetInventoryIconTexture() : null;
        }

        private static void Fill(Rect area, Color color)
        {
            var previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(area, Texture2D.whiteTexture);
            GUI.color = previous;
        }

        private void Text(Rect area, string value, int size, bool bold = false)
        {
            if (!labelStyles.TryGetValue((size, bold), out var style))
            {
                style = new GUIStyle(GUI.skin.label)
                {
                    fontSize = size,
                    fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
                    alignment = TextAnchor.MiddleLeft
                };
                labelStyles.Add((size, bold), style);
            }
            GUI.Label(area, value, style);
        }

        public void Dispose()
        {
            foreach (var camera in mouseCameras)
                if (camera) camera.useMouse = true;
            foreach (var handle in icons.Values)
                if (handle.IsValid()) Addressables.Release(handle);
        }
    }
}
