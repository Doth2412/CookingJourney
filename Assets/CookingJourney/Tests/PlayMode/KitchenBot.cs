using System.Linq;
using CookingJourney.Core;
using CookingJourney.Game;
using UnityEngine;

/// <summary>Plays classic burgers through the same prompts and clicks as a player, but never misses.</summary>
public sealed class KitchenBot
{
    private readonly PlayerHand hand = Object.FindAnyObjectByType<PlayerHand>();
    private readonly CustomerLine line = Object.FindAnyObjectByType<CustomerLine>();
    private readonly AssemblyBoard board = Object.FindAnyObjectByType<AssemblyBoard>();
    private readonly IngredientCrate buns = FindCrate("bun");
    private readonly IngredientCrate patties = FindCrate("patty");
    private readonly CookingSlot[] slots;

    public KitchenBot()
    {
        CookingStation griddle = Object.FindObjectsByType<CookingStation>().Single(station => station.name == "Griddle");
        slots = griddle.GetComponentsInChildren<CookingSlot>();
    }

    /// <summary>Does everything that is useful right now.</summary>
    public void Act()
    {
        foreach (CookingSlot slot in slots.Where(slot => slot.Item != null))
        {
            CookingProcess cooking = slot.Item.Cooking;
            if (cooking.HeatedSide != Doneness.Perfect) continue;
            if (!cooking.IsReady) Click(slot);
            else ServeWith(slot);
        }

        int cookingCount = slots.Count(slot => slot.Item != null);
        foreach (CookingSlot slot in slots.Where(slot => slot.Item == null))
        {
            if (cookingCount++ >= line.Waiting.Count()) return;
            Click(patties);
            Click(slot);
        }
    }

    private void ServeWith(CookingSlot slot)
    {
        CustomerAvatar customer = line.Waiting.OrderBy(avatar => avatar.Order.PatienceLeft).FirstOrDefault();
        if (customer == null) return;
        Click(buns);
        Click(board);
        Click(slot);
        Click(board);
        Click(buns);
        Click(board);
        Click(board);
        Click(customer);
    }

    public void Click(Interactable target)
    {
        string prompt = target.GetPrompt(hand);
        Debug.Assert(prompt != null, $"{target.name} offers nothing to do.");
        if (prompt != null) target.Interact(hand);
    }

    private static IngredientCrate FindCrate(string id) =>
        Object.FindObjectsByType<IngredientCrate>().Single(crate => crate.IngredientId == id);
}
