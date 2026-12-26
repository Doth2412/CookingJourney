using System;
using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Shows the orders of the current shift as customers at the counter.</summary>
    public sealed class CustomerLine : MonoBehaviour
    {
        [SerializeField] private CustomerAvatar avatarPrefab;
        [Tooltip("One entrance per act.")]
        [SerializeField] private Transform[] doors;
        [SerializeField] private Transform[] spots;
        [SerializeField] private CustomerLook[] looks;

        private readonly Dictionary<CustomerOrder, CustomerAvatar> avatars = new Dictionary<CustomerOrder, CustomerAvatar>();
        private GameServices services;

        public IEnumerable<CustomerAvatar> Waiting => avatars.Values;
        public int WaitingCount => avatars.Count;
        public int Stage { get; set; }

        private Transform Door => doors[Stage];

        public event Action<CustomerAvatar, Sale, FoodGrade> Served;

        public void Construct(GameServices gameServices)
        {
            services = gameServices;
            services.Session.Day.PhaseChanged += phase =>
            {
                if (phase == DayPhase.Service) Follow(services.Session.Day.Shift);
            };
        }

        public CustomerAvatar Find(CustomerOrder order) => avatars.TryGetValue(order, out CustomerAvatar avatar) ? avatar : null;

        private void Follow(ServiceShift shift)
        {
            shift.OrderPlaced += Welcome;
            shift.OrderServed += Thank;
            shift.DishRefused += Refuse;
            shift.CustomerLeft += Lose;
        }

        private void Welcome(CustomerOrder order)
        {
            CustomerAvatar avatar = Instantiate(avatarPrefab, Door.position, Door.rotation, transform);
            avatar.Construct(services);
            avatar.Enter(order, looks.First(look => look.customerId == order.Customer.Id), spots[order.Spot]);
            avatars.Add(order, avatar);
            services.Audio.Play(Sound.Door, Door.position);
            services.Audio.Greet(order.Customer.Id, Door.position);
        }

        private void Thank(CustomerOrder order, Sale sale, FoodGrade grade)
        {
            Vector3 position = avatars[order].transform.position;
            services.Audio.Play(Sound.Cash, position);
            if (grade == FoodGrade.Perfect) services.Audio.Play(Sound.Cheer, position);
            services.Audio.Thank(order.Customer.Id, position);
            Served?.Invoke(avatars[order], sale, grade);
            if (grade == FoodGrade.Perfect) services.Juice.Burst(avatars[order].BubblePosition, new Color(1, 0.84f, 0.3f), 16);
            SendAway(order, isHappy: true);
        }

        private void Refuse(CustomerOrder order)
        {
            services.Audio.Play(Sound.Refuse, avatars[order].transform.position);
            avatars[order].ShowRefusal();
        }

        private void Lose(CustomerOrder order)
        {
            services.Audio.Complain(order.Customer.Id, avatars[order].transform.position);
            SendAway(order, isHappy: false);
        }

        private void SendAway(CustomerOrder order, bool isHappy)
        {
            avatars[order].Leave(Door.position, isHappy);
            avatars.Remove(order);
        }
    }
}
