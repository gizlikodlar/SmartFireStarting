using System;
using System.Linq;

namespace SmartFireStarting
{
    internal enum Starter { BurningTorch, MagnifyingLens, WoodenMatches, CardboardMatches, Firestriker, BurningFlare, BurningMarineFlare }
    internal enum Tinder { TinderPlug, Newsprint, NewsprintRoll, CatTailHead, BirchBark }
    internal enum Fuel { FullyReadResearchBook, OrdinaryBook, Stick, ReclaimedWood, CedarFirewood, FirFirewood, Torch, UnfinishedResearchBook }
    internal enum AccelerantSupply { Accelerant, Gunpowder, LampOil }
    [Flags]
    internal enum Exclusion { None = 0, BirchBark = 1, Accelerant = 2, Gunpowder = 4, LampOil = 8, Torch = 16, UnfinishedResearchBook = 32, FullyReadResearchBook = 64,
        Defaults = BirchBark | Accelerant | Gunpowder | LampOil | Torch | UnfinishedResearchBook }
    internal enum ResetMode { KeepCurrent, RestoreDefaults }

    internal sealed class Priorities
    {
        internal static readonly Priorities Default = new(
            DefaultStarterOrder(), Enum.GetValues<Tinder>(), Enum.GetValues<Fuel>(), Enum.GetValues<AccelerantSupply>(), Exclusion.Defaults);
        internal static Priorities Confirmed { get; set; } = Default;

        internal static Starter[] DefaultStarterOrder() => new[]
        {
            Starter.BurningTorch, Starter.BurningFlare, Starter.BurningMarineFlare,
            Starter.MagnifyingLens, Starter.Firestriker, Starter.WoodenMatches, Starter.CardboardMatches
        };

        internal readonly int[] Starters;
        internal readonly int[] Tinder;
        internal readonly int[] Fuel;
        internal readonly int[] Accelerants;
        internal readonly Exclusion Excluded;

        internal static Exclusion AccelerantExclusion(int kind) => kind switch
        {
            (int)AccelerantSupply.Accelerant => Exclusion.Accelerant,
            (int)AccelerantSupply.Gunpowder => Exclusion.Gunpowder,
            (int)AccelerantSupply.LampOil => Exclusion.LampOil,
            _ => Exclusion.None
        };

        internal static Exclusion FuelExclusion(int kind) => kind switch
        {
            (int)SmartFireStarting.Fuel.FullyReadResearchBook => Exclusion.FullyReadResearchBook,
            (int)SmartFireStarting.Fuel.Torch => Exclusion.Torch,
            (int)SmartFireStarting.Fuel.UnfinishedResearchBook => Exclusion.UnfinishedResearchBook,
            _ => Exclusion.None
        };

        internal Priorities(Starter[] starters, Tinder[] tinder, Fuel[] fuel, AccelerantSupply[] accelerants, Exclusion excluded)
        {
            Starters = Ranks(starters);
            Tinder = Ranks(tinder);
            Fuel = Ranks(fuel);
            Accelerants = Ranks(accelerants);
            Excluded = excluded;
        }

        private static int[] Ranks<T>(T[] order) where T : struct, Enum
        {
            var ranks = new int[order.Length];
            for (int i = 0; i < order.Length; i++) ranks[Convert.ToInt32(order[i])] = i;
            return ranks;
        }

        internal static int Rank(int[] ranks, int kind) => (uint)kind < (uint)ranks.Length ? ranks[kind] : kind;
    }
}
