using CookingJourney.Game;
using UnityEngine;

namespace CookingJourney.Editor
{
    /// <summary>Describes the two prefabs of one act. A new act is a new subclass in the list of <see cref="ActPrefabs"/>.</summary>
    public abstract class ActBuilder
    {
        /// <summary>Counted from one, as in the name of the prefabs.</summary>
        public abstract int Number { get; }

        /// <summary>Sky, sun, strength of the sun, then the light from above, around and below.</summary>
        protected abstract (string sky, string sun, float strength, string above, string around, string below) Light { get; }

        /// <summary>Where customers come in.</summary>
        protected abstract Vector3 Door { get; }

        /// <summary>The restaurant from the customers' side. It stays right of the title, so the camera looks past its middle.</summary>
        protected abstract (Vector3 from, Vector3 lookAt) TitleShot { get; }

        /// <summary>The building and everything that goes away with it.</summary>
        protected abstract void BuildRoom(PartBuilder room);

        /// <summary>What stays in every later act.</summary>
        protected abstract void BuildAdditions(PartBuilder additions);

        public RestaurantPlan.ActEntry Build(string folder, Material smoke)
        {
            var room = new PartBuilder($"Act{Number}_Room", smoke);
            BuildRoom(room);
            Describe(room.Root);

            var additions = new PartBuilder($"Act{Number}_Additions", smoke);
            BuildAdditions(additions);
            SeatPlan.AddSpots(additions, Number);
            return new RestaurantPlan.ActEntry { room = room.Save(folder).GetComponent<ActRoom>(), additions = additions.Save(folder) };
        }

        private void Describe(Transform room)
        {
            room.gameObject.AddComponent<ActRoom>()
                .Set("door", SceneKit.Point(room, "Door", Door))
                .Set("light", property =>
                {
                    property.FindPropertyRelative("sky").colorValue = KitchenAssets.ParseColor(Light.sky);
                    property.FindPropertyRelative("sun").colorValue = KitchenAssets.ParseColor(Light.sun);
                    property.FindPropertyRelative("sunIntensity").floatValue = Light.strength;
                    property.FindPropertyRelative("above").colorValue = KitchenAssets.ParseColor(Light.above);
                    property.FindPropertyRelative("around").colorValue = KitchenAssets.ParseColor(Light.around);
                    property.FindPropertyRelative("below").colorValue = KitchenAssets.ParseColor(Light.below);
                })
                .Set("titleShot", property =>
                {
                    property.FindPropertyRelative("from").vector3Value = TitleShot.from;
                    property.FindPropertyRelative("lookAt").vector3Value = TitleShot.lookAt;
                });
        }

        /// <summary>The colliders of a big room. Its model already has the walls.</summary>
        protected static void Hall(PartBuilder room, float halfWidth, float front, float height)
        {
            const float back = -2.45f;
            const float doorHalfWidth = 1.5f;
            float depth = front - back;
            float middle = (front + back) / 2;
            float panel = halfWidth - doorHalfWidth;
            room.Solid("Floor", new Vector3(0, -0.06f, middle), new Vector3(halfWidth * 2, 0.1f, depth));
            room.Solid("Back wall", new Vector3(0, height / 2, back - 0.05f), new Vector3(halfWidth * 2, height, 0.1f));
            foreach (int side in new[] { -1, 1 })
            {
                room.Solid("Side wall", new Vector3(side * halfWidth, height / 2, middle), new Vector3(0.1f, height, depth));
                room.Solid("Front wall", new Vector3(side * (doorHalfWidth + panel / 2), height / 2, front), new Vector3(panel, height, 0.1f));
            }
            Bounds(room, halfWidth, front);
        }

        protected static void Bounds(PartBuilder room, float halfWidth, float front)
        {
            float middle = (front - 2.5f) / 2;
            SceneKit.Barrier(room.Root, new Vector3(0, 2, front), new Vector3(halfWidth * 2, 4, 0.2f));
            foreach (int side in new[] { -1, 1 })
                SceneKit.Barrier(room.Root, new Vector3(side * halfWidth, 2, middle), new Vector3(0.2f, 4, front + 3));
        }
    }
}
