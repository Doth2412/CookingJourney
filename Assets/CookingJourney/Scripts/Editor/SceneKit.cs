using CookingJourney.Game;
using UnityEditor;
using UnityEngine;

namespace CookingJourney.Editor
{
    /// <summary>The smallest bricks: points, models, colliders and sounds. They know nothing about acts.</summary>
    public static class SceneKit
    {
        public static Transform Point(Transform parent, string name, Vector3 worldPosition)
        {
            Transform point = new GameObject(name).transform;
            point.SetParent(parent, false);
            point.position = worldPosition;
            return point;
        }

        /// <summary>Places a model from ArtSource. Models have no colliders.</summary>
        public static GameObject Model(string name, Transform parent, Vector3 position, float yaw = 0)
        {
            var model = (GameObject)PrefabUtility.InstantiatePrefab(KitchenAssets.Model(name));
            model.transform.SetParent(parent, false);
            model.transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));
            return model;
        }

        /// <summary>An invisible wall, floor or piece of furniture that stops the player, food and the view ray.</summary>
        public static void Solid(Transform parent, string name, Vector3 center, Vector3 size) =>
            Point(parent, name, center).gameObject.AddComponent<BoxCollider>().size = size;

        /// <summary>Keeps the player inside. Nobody sees it.</summary>
        public static void Barrier(Transform parent, Vector3 center, Vector3 size)
        {
            Transform barrier = Point(parent, "Barrier", center);
            barrier.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
            barrier.gameObject.AddComponent<BoxCollider>().size = size;
        }

        public static void Spin(Transform part, Vector3 degreesPerSecond) => part.gameObject.AddComponent<Spinner>()
            .Set("degreesPerSecond", property => property.vector3Value = degreesPerSecond);

        /// <summary>A sound from one place that goes on until it is stopped.</summary>
        public static AudioSource Loop(GameObject owner, string effect)
        {
            var source = owner.AddComponent<AudioSource>();
            source.clip = AudioAssets.Effect(effect);
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 0.85f;
            return source;
        }

        /// <summary>Small round puffs, so no transparent material is needed.</summary>
        public static ParticleSystem Smoke(Transform parent, Vector3 position, float puffSize, Material material)
        {
            ParticleSystem smoke = Particles(Point(parent, "Smoke", position).gameObject, material);
            ParticleSystem.MainModule main = smoke.main;
            main.playOnAwake = false;
            main.startLifetime = 1.1f;
            main.startSpeed = 0.5f;
            main.startSize = puffSize;
            main.startColor = new Color(0.25f, 0.25f, 0.25f);
            ParticleSystem.ShapeModule shape = smoke.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 12;
            shape.radius = 0.05f;
            shape.rotation = new Vector3(-90, 0, 0);
            ParticleSystem.SizeOverLifetimeModule size = smoke.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, 0.4f), new Keyframe(0.4f, 1), new Keyframe(1, 0)));
            return smoke;
        }

        /// <summary>A world-space particle system that only emits when told to.</summary>
        public static ParticleSystem Particles(GameObject target, Material material)
        {
            var particles = target.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = particles.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 1000;
            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 0;
            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Mesh;
            renderer.mesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return particles;
        }
    }
}
