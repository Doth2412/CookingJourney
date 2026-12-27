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
        [SerializeField] private CustomerLook[] looks;

        private readonly Dictionary<CustomerOrder, CustomerAvatar> avatars = new Dictionary<CustomerOrder, CustomerAvatar>();
        private GameServices services;
        private RestaurantLayout restaurant;

        public IEnumerable<CustomerAvatar> Waiting => avatars.Values;
        public int WaitingCount => avatars.Count;

        private Transform Door => restaurant.Room.Door;

        public event Action<CustomerAvatar, Sale, FoodGrade> Served;

        /// <summary>Someone complains about the prices, with their head at this place.</summary>
        public event Action<Vector3> PricesRefused;

        public void Construct(GameServices gameServices, RestaurantLayout layout)
        {
            restaurant = layout;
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
            shift.CustomerPutOff += PutOff;
        }

        private void Welcome(CustomerOrder order)
        {
            CustomerAvatar avatar = Instantiate(avatarPrefab, Door.position, Door.rotation, transform);
            avatar.Construct(services);
            avatar.Enter(order, LookOf(order.Customer), restaurant.SpotOf(order.Spot));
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

        private void PutOff(CustomerProfile customer)
        {
            var grumbler = new GameObject("Price grumbler").AddComponent<PriceGrumbler>();
            grumbler.transform.SetParent(transform);
            grumbler.transform.SetPositionAndRotation(Door.position, Door.rotation);
            grumbler.Enter(LookOf(customer), PlaceToReadPrices(), () =>
            {
                services.Audio.Complain(customer.Id, grumbler.transform.position);
                PricesRefused?.Invoke(grumbler.HeadPosition);
            });
        }

        /// <summary>Partway to a seat, so that they never stand where someone is eating.</summary>
        private Vector3 PlaceToReadPrices()
        {
            const float shareOfWay = 0.6f;
            Vector3 spot = restaurant.SpotOf(UnityEngine.Random.Range(0, services.Session.Shop.Stats.Spots)).position;
            Vector3 place = Vector3.Lerp(Door.position, spot, shareOfWay);
            place.y = Door.position.y;
            return place;
        }

        private CustomerLook LookOf(CustomerProfile customer) => looks.First(look => look.customerId == customer.Id);

        private void SendAway(CustomerOrder order, bool isHappy)
        {
            avatars[order].Leave(Door.position, isHappy);
            avatars.Remove(order);
        }
    }
}
