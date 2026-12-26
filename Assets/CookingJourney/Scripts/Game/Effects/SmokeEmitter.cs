using UnityEngine;

namespace CookingJourney.Game
{
    public static class SmokeEmitter
    {
        /// <summary>Sets the puffs per second. At zero the system stops, so it costs nothing once the last puff is gone.</summary>
        public static void SetRate(this ParticleSystem smoke, float rate)
        {
            ParticleSystem.EmissionModule emission = smoke.emission;
            emission.rateOverTime = rate;
            if (rate > 0 && !smoke.isEmitting) smoke.Play();
            else if (rate <= 0 && smoke.isEmitting) smoke.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}
