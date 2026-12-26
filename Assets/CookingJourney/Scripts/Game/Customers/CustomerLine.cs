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
        [Serializable]
        private struct CustomerColor
        {
            public string customerId;
            public Color color;
        }

        [SerializeField] private CustomerAvatar avatarPrefab;
        [SerializeField] private Transform door;
        [SerializeField] private Transform[] spots;
        [SerializeField] private CustomerColor[] colors;

        private readonly Dictionary<CustomerOrder, CustomerAvatar> avatars = new Dictionary<CustomerOrder, CustomerAvatar>();
        private GameServices services;

        public IEnumerable<CustomerAvatar> Waiting => avatars.Values;

        public event Action<CustomerAvatar, Sale, FoodGrade> Served;

        public void Construct(GameServices gameServices)
        {
            services = gameServices;
            services.Session.Day.PhaseChanged += phase =>
            {
                if (phase == DayPhase.Service) Follow(services.Session.Day.Shift);
            };
        }

        private void Follow(ServiceShift shift)
        {
            shift.OrderPlaced += Welcome;
            shift.OrderServed += Thank;
            shift.DishRefused += Refuse;
            shift.CustomerLeft += Lose;
        }

        private void Welcome(CustomerOrder order)
        {
            CustomerAvatar avatar = Instantiate(avatarPrefab, door.position, door.rotation, transform);
            avatar.Construct(services);
            avatar.Enter(order, colors.First(entry => entry.customerId == order.Customer.Id).color, spots[order.Spot].position);
            avatars.Add(order, avatar);
        }

        private void Thank(CustomerOrder order, Sale sale, FoodGrade grade)
        {
            services.Audio.Play(grade == FoodGrade.Perfect ? Sound.Cheer : Sound.Cash, avatars[order].transform.position);
            Served?.Invoke(avatars[order], sale, grade);
            SendAway(order);
        }

        private void Refuse(CustomerOrder order)
        {
            services.Audio.Play(Sound.Refuse, avatars[order].transform.position);
            avatars[order].ShowRefusal();
        }

        private void Lose(CustomerOrder order)
        {
            services.Audio.Play(Sound.Refuse, avatars[order].transform.position);
            SendAway(order);
        }

        private void SendAway(CustomerOrder order)
        {
            avatars[order].Leave(door.position);
            avatars.Remove(order);
        }
    }
}
