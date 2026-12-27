using System;
using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Finds what the player looks at and passes the buttons to the current tool.</summary>
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [Serializable]
        private struct ToolModel
        {
            public ToolKind kind;
            public GameObject model;
        }

        private const float Reach = 2.8f;
        private const float AimRadius = 0.06f;
        private const float SeasonReach = 6f;
        private const float SeasonSeconds = 0.5f;

        [SerializeField] private Transform eye;
        [SerializeField] private PlayerHand hand;
        [SerializeField] private PlayerController controller;
        [SerializeField] private ToolModel[] toolModels;

        private PlayerInputReader input;
        private ToolContext context;
        private FoodDropper dropper;
        private Tool[] tools;
        private float seasonTime;

        /// <summary>What the player looks at within reach, or null.</summary>
        public Interactable Target => context.Target;

        /// <summary>What the buttons would do now, or null.</summary>
        public string Prompt { get; private set; }

        /// <summary>How far the sauce has been worked in, from 0 to 1.</summary>
        public float SeasonProgress => seasonTime / SeasonSeconds;

        public bool CanDrop => !hand.IsEmpty;

        public Tool Current { get; private set; }
        public IEnumerable<Tool> OwnedTools => tools.Where(IsOwned);

        public void Construct(GameServices services)
        {
            input = new PlayerInputReader();
            context = new ToolContext(services, hand, eye);
            dropper = new FoodDropper(services, transform);
            tools = new Tool[] { new HandTool(context), new PattyGun(context), new SauceHose(context), new GravityGlove(context) };
            services.Session.Shop.StatsChanged += ApplyStats;
            ApplyStats();
        }

        public void Select(ToolKind kind)
        {
            Tool tool = tools.First(candidate => candidate.Kind == kind);
            if (!IsOwned(tool)) return;
            Current = tool;
            foreach (ToolModel entry in toolModels) entry.model.SetActive(entry.kind == kind);
        }

        private void ApplyStats()
        {
            hand.Capacity = context.Stats.HandSize;
            if (Current == null || !IsOwned(Current)) Select(ToolKind.Hand);
        }

        private bool IsOwned(Tool tool) => context.Stats.Tools.Contains(tool.Kind);

        private void Update()
        {
            if (context == null) return;
            context.Target = controller.HasControl ? FindTarget() : null;
            Prompt = controller.HasControl ? Current.GetPrompt() : null;
            if (!controller.HasControl) return;

            SwitchTool();
            hand.Shake(input.Look.magnitude);
            if (input.UsePressed) Current.Press();
            if (input.UseHeld) Current.Hold(Time.deltaTime);
            if (input.SpecialPressed) Current.PressSpecial();
            if (input.DropPressed && CanDrop) dropper.Drop(hand.Release());
            Season();
        }

        private void SwitchTool()
        {
            int index = input.ToolKeyPressed;
            if (index >= 0) Select(tools[index].Kind);
            int scroll = input.ToolScroll;
            if (scroll == 0) return;
            Tool[] owned = OwnedTools.ToArray();
            Select(owned[(Array.IndexOf(owned, Current) + scroll + owned.Length) % owned.Length].Kind);
        }

        /// <summary>A flying dish in view comes first, then what is in the hand.</summary>
        private void Season()
        {
            ISeasonable food = context.Stats.CanSeason && input.SeasonHeld ? FindSeasonable() : null;
            if (food == null)
            {
                seasonTime = 0;
                return;
            }
            seasonTime += Time.deltaTime;
            if (seasonTime < SeasonSeconds) return;
            seasonTime = 0;
            food.Season();
            context.Services.Audio.Play(Sound.Season, eye.position);
        }

        private ISeasonable FindSeasonable()
        {
            const float angle = 12;
            DeliveryView dish = context.Thrower.InView<DeliveryView>(angle, SeasonReach).FirstOrDefault(view => view.CanSeason);
            return dish != null ? dish : (ISeasonable)hand.Items.LastOrDefault(item => item.CanSeason);
        }

        /// <summary>A precise ray wins. A thicker one forgives a near miss.</summary>
        private Interactable FindTarget()
        {
            var ray = new Ray(eye.position, eye.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, Reach) && hit.collider.GetComponentInParent<Interactable>() is Interactable exact)
                return exact;
            return Physics.SphereCast(ray, AimRadius, out hit, Reach) ? hit.collider.GetComponentInParent<Interactable>() : null;
        }
    }
}
