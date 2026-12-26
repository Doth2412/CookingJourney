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
        public static Action<RestaurantStats> Unlock(string recipeId) => stats => stats.UnlockedRecipes.Add(recipeId);
        public static Action<RestaurantStats> GriddleSlots(int count) => stats => stats.GriddleSlots = count;
        public static Action<RestaurantStats> FlipWidth(int count) => stats => stats.FlipWidth = count;
        public static Action<RestaurantStats> WalkSpeed(float factor) => stats => stats.WalkSpeed *= factor;
        public static Action<RestaurantStats> MenuSlots(int count) => stats => stats.MenuSlots = count;
        public static Action<RestaurantStats> Patience(float factor) => stats => stats.PatienceFactor *= factor;
    }
}
