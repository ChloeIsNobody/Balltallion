using Balltallion.Players;
using Balltallion.UI.Components;
using Balltallion.UI.Components.Navigation;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Balltallion.UI.Shop
{
    public class ShopManager : MonoBehaviour
    {
        [SerializeField] private ShopDataSO shopData;
        [SerializeField] private LocalPlayerSO player1;
        [SerializeField] private LocalPlayerSO player2;
        
        [SerializeField, Scene] private string nextSceneToLoad;

        [Header("References")]
        [SerializeField] private NavigationManager navigationManager;
        [SerializeField] private Transform ballRack;
        [SerializeField] private Transform equipableRack;
        [SerializeField] private GachaponMachine gachaponMachine;
        [SerializeField] private ShopEntrySlot shopEntrySlotPrefab;
        [SerializeField] private LockInTimer lockInTimer;
        [SerializeField] private LockInPrompt lockInPrompt;
        [SerializeField] private TextMeshProUGUI player1ReadyLabel;
        [SerializeField] private TextMeshProUGUI player2ReadyLabel;
        
        [Header("Audio")]
        [SerializeField] private AudioSource shopBgmSource;

        private Selectable defaultSelection;
        private void Awake()
        {
            GenerateItemSlots();
            gachaponMachine.Initialize(shopData);
            navigationManager.SetDefaultSelectionForPlayer(player1, defaultSelection);
            navigationManager.SetDefaultSelectionForPlayer(player2, defaultSelection);
            
            shopBgmSource.Play();
        }
        
        private void Start()
        {
            player1.SetReady(false);
            player1.SetCoins(shopData.firstPlayerCoins);
            
            player2.SetReady(false);
            player2.SetCoins(shopData.secondPlayerCoins);
        }

        private void OnEnable()
        {
            navigationManager.OnPlayerTurnStarted += OnPlayerTurnStarted;
            lockInTimer.OnTimerCompleted += ShopActionCompleted;
            lockInPrompt.OnLockedIn += OnReadyButtonPressed;
            gachaponMachine.OnUsed += ShopActionCompleted;
        }

        private void OnDisable()
        {
            navigationManager.OnPlayerTurnStarted -= OnPlayerTurnStarted;
            lockInTimer.OnTimerCompleted -= ShopActionCompleted;
            lockInPrompt.OnLockedIn -= OnReadyButtonPressed;
            gachaponMachine.OnUsed -= ShopActionCompleted;
        }

        private void OnReadyButtonPressed()
        {
            navigationManager.GetCurrentPlayer().SetReady(true);
            TextMeshProUGUI readyLabel = navigationManager.GetCurrentPlayer() == player1 ? player1ReadyLabel : player2ReadyLabel;
            readyLabel.enabled = true;
            ShopActionCompleted();
        }

        private void ShopActionCompleted()
        {
            if (AreBothPlayersReady())
            {
                SceneManager.LoadScene(nextSceneToLoad);
                return;
            }
            if (navigationManager.GetNextPlayer().IsReady()) return;
            navigationManager.EndPlayerTurn();
        }

        private void OnPlayerTurnStarted(LocalPlayerSO player)
        {
            lockInTimer.StartTimerForPlayer(player);
            lockInPrompt.SetTargetPlayer(player);
            lockInPrompt.SetActive(true);
        }

        private void GenerateItemSlots()
        {
            for (int i = 0; i < shopData.ballsToStock; i++)
            {
                ShopEntrySlot slot = Instantiate(shopEntrySlotPrefab, ballRack);
                slot.Initialize(shopData, ShopEntrySlot.EntryTypes.Balls, i);
                slot.OnPurchaseSuccess += ShopActionCompleted;
                if (i == 0) defaultSelection = slot.GetComponentInChildren<Selectable>();
            }
            
            for (int i = 0; i < shopData.equipablesToStock; i++)
            {
                ShopEntrySlot slot = Instantiate(shopEntrySlotPrefab, equipableRack);
                slot.Initialize(shopData, ShopEntrySlot.EntryTypes.Equipables);
                slot.OnPurchaseSuccess += ShopActionCompleted;
            }
        }
        
        private bool AreBothPlayersReady() => player1.IsReady() && player2.IsReady();
    }
}