using System.Linq;
using CookingJourney.Game;
using UnityEditor;

namespace CookingJourney.Editor
{
    /// <summary>Writes the prefabs of all acts and lists them in the plan that the scene reads.</summary>
    public static class ActPrefabs
    {
        private const string Folder = KitchenAssets.Root + "/Prefabs/Acts";

        private static ActBuilder[] Acts => new ActBuilder[] { new ActOneBuilder(), new ActTwoBuilder(), new ActThreeBuilder(), new ActFourBuilder() };

        [MenuItem("Cooking Journey/Rebuild Act Prefabs")]
        private static void Rebuild()
        {
            const string warning = "This replaces the prefabs in Prefabs/Acts. Changes made in them by hand are lost.";
            if (EditorUtility.DisplayDialog("Rebuild Act Prefabs", warning, "Rebuild", "Cancel")) Build();
        }

        public static void Build()
        {
            var assets = new KitchenAssets();
            KitchenAssets.CreateFolder("Prefabs/Acts");
            RestaurantPlan.ActEntry[] entries = Acts.Select(act => act.Build(Folder, assets.Smoke)).ToArray();
            assets.Plan.SetArray("acts", entries, (element, entry) =>
            {
                element.FindPropertyRelative("room").objectReferenceValue = entry.room;
                element.FindPropertyRelative("additions").objectReferenceValue = entry.additions;
            });
            AssetDatabase.SaveAssets();
        }
    }
}
