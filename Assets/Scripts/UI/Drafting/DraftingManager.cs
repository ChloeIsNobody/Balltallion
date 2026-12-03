using Balltallion.Players;
using Balltallion.UI.Components;
using Balltallion.UI.Components.Navigation;
using NaughtyAttributes;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Balltallion.UI.Drafting
{
    public class DraftingManager : MonoBehaviour
    {
        [SerializeField] private LocalPlayerSO player1;
        [SerializeField] private LocalPlayerSO player2;
        [SerializeField, Scene] private string nextSceneToLoad;
        [SerializeField, Range(0.0f, 1.0f)] private float inactiveScreenFade = 0.25f;
        
        [Header("References")]
        [SerializeField] private NavigationManager navigationManager;
        [SerializeField] private LockInPrompt lockInPrompt;
        [SerializeField] private LockInTimer lockInTimer;
         
        [Space]
        [SerializeField] private PlayerInventoryUI playerInventoryUI1;
        [SerializeField] private PlayerInventoryUI playerInventoryUI2;
        [SerializeField] private Image player1PanelFade;
        [SerializeField] private Image player2PanelFade;
        [SerializeField] private TextMeshProUGUI player1ReadyText;
        [SerializeField] private TextMeshProUGUI player2ReadyText;
        
        [Header("Audio")]
        [SerializeField] private AudioSource draftingBgmSource;

        private BallLoadout currentBallLoadout;
        
        private void Awake()
        {
            player1.SetReady(false);
            player1.teamLoadout.ResetSelection();
            playerInventoryUI1.BindToPlayer(player1);
            navigationManager.SetDefaultSelectionForPlayer(player1, playerInventoryUI1.GetFirstBallSlot());
            
            player2.SetReady(false);
            player2.teamLoadout.ResetSelection();
            playerInventoryUI2.BindToPlayer(player2);
            navigationManager.SetDefaultSelectionForPlayer(player2, playerInventoryUI2.GetFirstBallSlot());
            
            draftingBgmSource.Play();
        }

        private void OnEnable()
        {
            navigationManager.OnPlayerTurnStarted += OnPlayerTurnStarted;
            lockInPrompt.OnLockedIn += OnLockedIn;
            lockInTimer.OnTimerCompleted += OnLockedIn;
        }

        private void OnDisable()
        {
            navigationManager.OnPlayerTurnStarted -= OnPlayerTurnStarted;
            lockInPrompt.OnLockedIn -= OnLockedIn;
            lockInTimer.OnTimerCompleted -= OnLockedIn;
        }
        
        private void Update()
        {
            lockInPrompt.SetActive(currentBallLoadout?.GetBallData() ?? false);
        }

        private void OnPlayerTurnStarted(LocalPlayerSO player)
        {
            currentBallLoadout = player.teamLoadout.GetSelectedLoadout();
            lockInTimer.StartTimerForPlayer(player);
            lockInPrompt.SetTargetPlayer(player);
            
            Image currentPlayerPanel = player == player1 ? player1PanelFade : player2PanelFade;
            Image otherPlayerPanel = player == player1 ? player2PanelFade : player1PanelFade;
            currentPlayerPanel.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
            otherPlayerPanel.color = new Color(0.0f, 0.0f, 0.0f, inactiveScreenFade);
        }

        private void OnLockedIn()
        {
            LocalPlayerSO currentPlayer = navigationManager.GetCurrentPlayer();
            PlayerTeamLoadout team = currentPlayer.teamLoadout;

            if (!team.GetSelectedLoadout().GetBallData()) AutoSlotBall(currentPlayer);
            
            team.SelectNextLoadout();
            if (IsPlayerReady(currentPlayer))
            {
                currentPlayer.SetReady(true);
                (currentPlayer == player1 ? player1ReadyText : player2ReadyText).enabled = true;
            }

            if (AreBothPlayersReady())
            {
                SceneManager.LoadScene(nextSceneToLoad);
                return;
            }
            if (navigationManager.GetNextPlayer().IsReady()) return;
            navigationManager.EndPlayerTurn();
        }

        private bool IsPlayerReady(LocalPlayerSO player)
        {
            bool allSlotsFilled = player.teamLoadout.GetUnfilledBallSlots() == 0;
            if (allSlotsFilled) return true;

            bool canDraftAnotherBall = false;
            PlayerInventory inventory = player.inventory;
            for (int i = 0; i < inventory.GetBallCount(); i++)
            {
                bool isBallEquipped = player.teamLoadout.GetBallFromInventoryIdx(i) != null;
                if (!isBallEquipped)
                {
                    canDraftAnotherBall = true;
                    break;
                }
            }

            return !canDraftAnotherBall;
        }
        
        private bool AreBothPlayersReady() => player1.IsReady() && player2.IsReady();

        private void AutoSlotBall(LocalPlayerSO player)
        {
            PlayerInventory inventory = player.inventory;
            PlayerTeamLoadout team = player.teamLoadout;
            Debug.Log("AUTO SLOTTING!");
            
            for (int i = 0; i < inventory.GetBallCount(); i++)
            {
                bool isBallEquipped = player.teamLoadout.GetBallFromInventoryIdx(i) != null;
                if (!isBallEquipped)
                {
                    Debug.Log($"{inventory.GetBallAtIdx(i).displayName}");
                    team.DraftBall(inventory.GetBallAtIdx(i), i);
                    return;
                }
            }
        }
    }
}