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
        [SerializeField] private IconSet icons;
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
        [SerializeField] private TitleView titleView;
        [SerializeField] private ManagementComputer computer;
        [SerializeField] private UIDocument document;

        private ISaveStore saves;
        private GameServices services;
        private ScreenManager screens;
        private Hud hud;

        /// <summary>Lets tests play without touching the player's save.</summary>
        [AutoStaticsCleanup]
        public static ISaveStore SaveStoreOverride { get; set; }

        /// <summary>The next load goes straight into the game. True after "new game", and in tests.</summary>
        [AutoStaticsCleanup]
        public static bool SkipsTitle { get; set; }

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
            ConnectUi(isNewGame);
            ConnectStory();
            if (SkipsTitle) Begin(content, isNewGame);
            else ShowTitle(() => Begin(content, isNewGame));
            SkipsTitle = false;
        }

        private void ShowTitle(System.Action begin)
        {
            titleView.Show(layout.Stage);
            music.IsTitle = true;
            screens.OpenTitle(() =>
            {
                titleView.Hide();
                music.IsTitle = false;
                begin();
            });
        }

        private void Begin(GameContent content, bool isNewGame)
        {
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

        private void ConnectUi(bool isNewGame)
        {
            var settings = new GameSettings(player, playerCamera, juice, music, Session.Day);
            VisualElement root = document.rootVisualElement;
            UiSounds.Attach(root, () => kitchenAudio.Play(Sound.Click, player.transform.position));
            hud = new Hud(root.Q("hud"), services, icons, customers, interactor, playerCamera, settings);
            screens = new ScreenManager(root, services, icons, player, settings, isNewGame, Restart, ReturnToTitle);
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

        private void OnApplicationQuit() => SaveBetweenShifts();

        private void SaveBetweenShifts()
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
            SkipsTitle = true;
            Reload();
        }

        private void ReturnToTitle()
        {
            SaveBetweenShifts();
            Reload();
        }

        private static void Reload() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
