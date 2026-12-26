using System.Linq;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>The body of one machine. It wobbles while it works, and smokes until someone knocks on it.</summary>
    public sealed class MachineStation : Interactable
    {
        private const float SmokePerSecond = 12;
        private const float HumVolume = 0.25f;

        [SerializeField] private string machineId;
        [SerializeField] private Transform model;
        [SerializeField] private Transform outlet;
        [SerializeField] private ParticleSystem smoke;
        [SerializeField] private Spinner spinner;
        [SerializeField] private AudioSource hum;

        private bool wasJammed;

        public string MachineId => machineId;
        public Vector3 Outlet => outlet.position;

        private Machine Machine => Session.Day.Phase == DayPhase.Service
            ? Session.Day.Machines.Machines.FirstOrDefault(machine => machine.Spec.Id == machineId)
            : null;

        private bool IsJammed => Machine != null && Machine.IsJammed;

        public override string GetPrompt(PlayerHand hand) => IsJammed ? $"Gõ cho {Machine.Spec.Name} chạy lại" : null;
        public override void Interact(PlayerHand hand) => Knock();
        public override bool CanReceive(CarriedItem item) => IsJammed;

        /// <summary>Throwing food at a machine also counts as a repair.</summary>
        public override void Receive(CarriedItem item)
        {
            Services.Juice.Burst(AimPoint, item.Color, 14);
            Destroy(item.gameObject);
            Knock();
        }

        private void Knock()
        {
            Machine?.Knock();
            Services.Audio.Play(Sound.Knock, transform.position);
            Services.Juice.Shake(0.2f);
        }

        private void Hum(bool isWorking)
        {
            hum.volume = Mathf.MoveTowards(hum.volume, isWorking ? HumVolume : 0, Time.deltaTime);
            if (isWorking && !hum.isPlaying) hum.Play();
            else if (hum.volume <= 0 && hum.isPlaying) hum.Stop();
        }

        private void Update()
        {
            if (Services == null) return;
            Machine machine = Machine;
            bool isJammed = machine != null && machine.IsJammed;
            if (isJammed && !wasJammed) Services.Audio.Play(Sound.Break, transform.position);
            wasJammed = isJammed;

            smoke.SetRate(isJammed ? SmokePerSecond : 0);
            bool isWorking = machine != null && !machine.IsIdle && !isJammed && Session.Day.Machines.HasPower;
            spinner.enabled = isWorking;
            Hum(isWorking);
            float wobble = isWorking ? Mathf.Sin(Time.time * 22) * 0.03f : 0;
            model.localScale = new Vector3(1 - wobble, 1 + wobble, 1 - wobble);
            model.localRotation = Quaternion.Euler(0, 0, isJammed ? 9 : 0);
        }
    }
}
