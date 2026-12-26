using System;
using System.Collections.Generic;

namespace CookingJourney.Core
{
    public enum UpgradeBranch { Menu, Kitchen, Shop }

    /// <summary>One step of a branch. New kinds of upgrades only need a new effect, not a new class.</summary>
    public sealed class Upgrade
    {
        private readonly Action<RestaurantStats>[] effects;

        public string Id { get; }
        public UpgradeBranch Branch { get; }
        public string Name { get; }
        public string Description { get; }
        public double Cost { get; }

        public Upgrade(string id, UpgradeBranch branch, string name, string description, double cost,
            params Action<RestaurantStats>[] effects)
        {
            Id = id;
            Branch = branch;
            Name = name;
            Description = description;
            Cost = cost;
            this.effects = effects;
        }

        public void Apply(RestaurantStats stats)
        {
            foreach (Action<RestaurantStats> effect in effects) effect(stats);
        }
    }

    /// <summary>The vocabulary used to describe upgrades in content files.</summary>
    public static class Effects
    {
        public static Action<RestaurantStats> Value(double factor) => stats => stats.ValueFactor *= factor;
        public static Action<RestaurantStats> Demand(double factor) => stats => stats.DemandFactor *= factor;
        public static Action<RestaurantStats> Patience(float factor) => stats => stats.PatienceFactor *= factor;
        public static Action<RestaurantStats> Spots(int extra) => stats => stats.Spots += extra;
        public static Action<RestaurantStats> Unlock(params string[] recipeIds) => stats => stats.UnlockedRecipes.UnionWith(recipeIds);
        public static Action<RestaurantStats> MenuSlots(int count) => stats => stats.MenuSlots = Math.Max(stats.MenuSlots, count);

        public static Action<RestaurantStats> GriddleSlots(int count) => stats => stats.GriddleSlots = Math.Max(stats.GriddleSlots, count);
        public static Action<RestaurantStats> FlipWidth(int count) => stats => stats.FlipWidth = Math.Max(stats.FlipWidth, count);
        public static Action<RestaurantStats> CookSpeed(float factor) => stats => stats.CookSpeed *= factor;
        public static Action<RestaurantStats> NeverBurns() => stats => stats.NeverBurns = true;
        public static Action<RestaurantStats> KeepsFoodFresh() => stats => stats.KeepsFoodFresh = true;

        public static Action<RestaurantStats> WalkSpeed(float factor) => stats => stats.WalkSpeed *= factor;
        public static Action<RestaurantStats> HandSize(int count) => stats => stats.HandSize = Math.Max(stats.HandSize, count);
        public static Action<RestaurantStats> Throwing() => stats => stats.CanThrow = true;
        public static Action<RestaurantStats> Seasoning() => stats => stats.CanSeason = true;
        public static Action<RestaurantStats> AssemblesBurgers() => stats => stats.AssemblesBurgers = true;
        public static Action<RestaurantStats> Tool(ToolKind tool) => stats => stats.Tools.Add(tool);

        public static Action<RestaurantStats> Machine(MachineSpec machine) => stats => stats.Machines.Add(machine);
        public static Action<RestaurantStats> MachineSpeed(float factor) => stats => stats.MachineSpeed *= factor;
    }
}
