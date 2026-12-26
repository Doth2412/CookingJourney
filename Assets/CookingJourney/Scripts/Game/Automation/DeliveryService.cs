using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Shows every delivery of the running shift.</summary>
    public sealed class DeliveryService : MonoBehaviour
    {
        [SerializeField] private RestaurantLayout restaurant;
        [SerializeField] private CustomerLine customers;
        [SerializeField] private GameObject droneModel;

        private readonly Dictionary<Delivery, DeliveryView> views = new Dictionary<Delivery, DeliveryView>();
        private GameServices services;

        public void Construct(GameServices gameServices)
        {
            services = gameServices;
            services.Session.Day.PhaseChanged += phase =>
            {
                if (phase != DayPhase.Service) return;
                services.Session.Day.Machines.Dispatched += Show;
                services.Session.Day.Machines.Ended += Remove;
            };
        }

        private void Show(Delivery delivery)
        {
            MachineStation station = restaurant.Machines.First(candidate => candidate.MachineId == delivery.MachineId);
            var view = new GameObject("Delivery").AddComponent<DeliveryView>();
            Transform model = services.Food.CreateModel(delivery.Order.Recipe.IngredientIds);
            view.Initialize(delivery, model, station.Outlet, customers.Find(delivery.Order).transform, droneModel);
            view.Construct(services);
            views.Add(delivery, view);
        }

        private void Remove(Delivery delivery)
        {
            Destroy(views[delivery].gameObject);
            views.Remove(delivery);
        }
    }
}
