using Balltallion.Players;
using Balltallion.UI.Components.Navigation;
using NaughtyAttributes;
using UnityEngine;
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
        
        [Space]
        [SerializeField] private PlayerInventoryUI playerInventoryUI1;
        [SerializeField] private PlayerInventoryUI playerInventoryUI2;
        [SerializeField] private Image player1PanelFade;
        [SerializeField] private Image player2PanelFade;

        private BallLoadout currentBallLoadout;
        
        private void Awake()
        {
            player1.teamLoadout.ResetSelection();
            playerInventoryUI1.BindToPlayer(player1);
            Selectable defaultSelection = playerInventoryUI1.GetFirstBallSlot();
            navigationManager.SetDefaultSelectionForPlayer(player1, defaultSelection);
            
            player2.teamLoadout.ResetSelection();
            playerInventoryUI2.BindToPlayer(player2);
            defaultSelection = playerInventoryUI2.GetFirstBallSlot();
            navigationManager.SetDefaultSelectionForPlayer(player2, defaultSelection);
        }

        private void OnEnable()
        {
            navigationManager.OnPlayerTurnStarted += OnPlayerTurnStarted;
            lockInPrompt.OnLockedIn += OnLockedIn;
        }

        private void OnDisable()
        {
            navigationManager.OnPlayerTurnStarted -= OnPlayerTurnStarted;
            lockInPrompt.OnLockedIn -= OnLockedIn;
        }
        
        private void Update()
        {
            lockInPrompt.SetActive(currentBallLoadout.GetBallData());
        }

        private void OnPlayerTurnStarted(LocalPlayerSO player)
        {
            currentBallLoadout = player.teamLoadout.GetSelectedLoadout();
            Image currentPlayerPanel = player == player1 ? player1PanelFade : player2PanelFade;
            Image otherPlayerPanel = player == player1 ? player2PanelFade : player1PanelFade;
            currentPlayerPanel.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
            otherPlayerPanel.color = new Color(0.0f, 0.0f, 0.0f, inactiveScreenFade);
        }

        private void OnLockedIn()
        {
            navigationManager.GetCurrentPlayer().teamLoadout.SelectNextLoadout();
            navigationManager.EndPlayerTurn();
        }
    }
}