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
        [SerializeField] private PlayerController player;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private PlayerHand hand;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private CustomerLine customers;
        [SerializeField] private RestaurantLayout layout;
        [SerializeField] private ManagementComputer computer;
        [SerializeField] private UIDocument document;

        private ISaveStore saves;
        private Interactable[] interactables;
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

            var services = new GameServices(Session, new FoodFactory(foodLook), kitchenAudio);
            interactables = FindObjectsByType<Interactable>(FindObjectsInactive.Include);
            foreach (Interactable interactable in interactables) interactable.Construct(services);
            customers.Construct(services);
            layout.Construct(Session.Shop);

            VisualElement root = document.rootVisualElement;
            hud = new Hud(root.Q("hud"), services, customers, interactor, playerCamera);
            screens = new ScreenManager(root, Session, player, Restart);
            computer.Opened += screens.OpenManagement;
            Session.Day.PhaseChanged += OnPhaseChanged;
            Session.Campaign.ActStarted += act => screens.Deliver(act.Opening);
            Session.Shop.Purchased += upgrade => kitchenAudio.Play(Sound.Buy, player.transform.position);
            if (isNewGame) screens.Deliver(content.Acts[0].Opening);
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
            if (Session != null && Session.Day.Phase == DayPhase.Management) saves.Save(Session.Capture());
        }

        /// <summary>Saves between shifts only, so quitting during service replays that day.</summary>
        private void OnPhaseChanged(DayPhase phase)
        {
            if (phase == DayPhase.Service) return;
            saves.Save(Session.Capture());
            if (phase != DayPhase.Management) return;
            hand.Discard();
            foreach (Interactable interactable in interactables)
                if (interactable != null) interactable.ResetForNewDay();
            screens.OpenManagement();
        }

        private void Restart()
        {
            saves.Delete();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
