using System.Linq;
using CookingJourney.Core;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>Starts the game: loads the save, builds the session and connects the scene to it.</summary>
    [DefaultExecutionOrder(100)]
    public sealed partial class GameRoot : MonoBehaviour
    {
        [SerializeField] private FoodLook foodLook;
        [SerializeField] private KitchenAudio kitchenAudio;
        [SerializeField] private MusicPlayer music;
        [SerializeField] private Juice juice;
        [SerializeField] private PlayerController player;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private PlayerHand hand;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private CustomerLine customers;
        [SerializeField] private DeliveryService deliveries;
        [SerializeField] private RestaurantLayout layout;
        [SerializeField] private CodeBoard codeBoard;
        [SerializeField] private ManagementComputer computer;
        [SerializeField] private UIDocument document;

        private ISaveStore saves;
        private GameServices services;
        private ScreenManager screens;
        private Hud hud;

        /// <summary>Lets tests play without touching the player's save.</summary>
        [AutoStaticsCleanup]
        public static ISaveStore SaveStoreOverride { get; set; }

        public GameSession Session { get; private set; }

        private void Start()
        {
            saves = SaveStoreOverride ?? JsonSaveStore.Default;
            GameContent content = GameCatalog.Create();
            SaveData save = saves.Load();
            bool isNewGame = save == null;
            Session = new GameSession(content, save ?? content.NewGame(), new System.Random());
            services = new GameServices(Session, new FoodFactory(foodLook, content), kitchenAudio, juice);

            ConnectScene();
            ConnectUi();
            ConnectStory();
            if (isNewGame) screens.Deliver(content.Acts[0].Opening);
            if (Session.Campaign.MustChooseEnding) screens.OpenEnding();
        }

        private void ConnectScene()
        {
            foreach (Interactable interactable in FindObjectsByType<Interactable>(FindObjectsInactive.Include)) interactable.Construct(services);
            interactor.Construct(services);
            customers.Construct(services);
            deliveries.Construct(services);
            layout.Construct(services);
            codeBoard.Construct(Session);
            music.Construct(Session);
        }

        private void ConnectUi()
        {
            var settings = new GameSettings(player, playerCamera, juice, Session.Day);
            VisualElement root = document.rootVisualElement;
            hud = new Hud(root.Q("hud"), services, customers, interactor, playerCamera, settings);
            screens = new ScreenManager(root, Session, player, settings, Restart);
            computer.Opened += screens.OpenManagement;
            Session.Day.PhaseChanged += OnPhaseChanged;
            Session.Shop.Purchased += upgrade => kitchenAudio.Play(Sound.Buy, player.transform.position);
        }

        private void ConnectStory()
        {
            Campaign campaign = Session.Campaign;
            campaign.StageChanged += () =>
            {
                ClearKitchen();
                screens.CloseManagement();
                Save();
                if (campaign.Ending == Ending.KeptRecipe) screens.Deliver(Endings.Kept);
                if (campaign.Ending == Ending.ReturnedRecipe) screens.Deliver(Endings.Returned);
            };
            campaign.ActStarted += act => screens.Deliver(act.Opening);
            campaign.EndlessCreditorPaid += () =>
                screens.Deliver(Endings.EndlessCreditor(campaign.Creditor, MoneyFormat.Format(Session.Debt.Remaining)));
            campaign.EndingReached += () =>
            {
                screens.CloseManagement();
                Save();
                screens.Deliver(Endings.Truth, screens.OpenEnding);
            };
            campaign.EpilogueFinished += () => screens.Deliver(Endings.LastWords, screens.OpenCredits);
        }

        private void Update()
        {
            if (PlayerInputReader.CancelPressed) screens.HandleCancel();
            Session.Day.Tick(Time.deltaTime);
            hud.Refresh();
        }

        private void OnDestroy() => Time.timeScale = 1;

        private void OnApplicationQuit()
        {
            if (Session != null && Session.Day.Phase == DayPhase.Management) Save();
        }

        /// <summary>Saves between shifts only, so quitting during service replays that day.</summary>
        private void OnPhaseChanged(DayPhase phase)
        {
            if (phase == DayPhase.Service) return;
            Save();
            if (phase != DayPhase.Management) return;
            ClearKitchen();
            if (!Session.Campaign.IsEpilogue) screens.OpenManagement();
        }

        private void ClearKitchen()
        {
            hand.Discard();
            foreach (FlyingFood food in FindObjectsByType<FlyingFood>()) Destroy(food.gameObject);
            foreach (Interactable interactable in services.Interactables.ToArray()) interactable.ResetForNewDay();
        }

        private void Save() => saves.Save(Session.Capture());

        private void Restart()
        {
            saves.Delete();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
