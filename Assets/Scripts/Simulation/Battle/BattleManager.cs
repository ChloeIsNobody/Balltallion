using System;
using System.Collections;
using System.Collections.Generic;
using Balltallion.Audio;
using Balltallion.Input;
using Balltallion.Players;
using Balltallion.Simulation.Teams;
using Balltallion.UI.Battle;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Balltallion.Simulation.Battle
{
    public class BattleManager : MonoBehaviour, IBattleManager
    {
        public event Action<TeamNames> OnBattleEnded; 
        
        [SerializeField, Scene] private string nextSceneToLoad;
        [SerializeField] private BallSpawner ballSpawner;
        [SerializeField] private BattleCountdownUI countdownUI;
        
        [SerializeField] private LocalPlayerSO player1;
        [SerializeField] private LocalPlayerSO player2;

        private PlayerTeamLoadout playerTeamLoadout1;
        private PlayerTeamLoadout playerTeamLoadout2;
        
        private BattleBall currentPlayerBall;
        private BattleBall currentOppBall;
        
        [Header("Audio")]
        [HorizontalLine(color: EColor.Gray, height: 1.5f)]
        [SerializeField] private BattleAudioHandler battleAudioHandler;
        
        private Coroutine currentState;
        
        private void Awake()
        {
            if (battleAudioHandler != null)
                battleAudioHandler.PlayBattleMusic();
            playerTeamLoadout1 = player1.teamLoadout;
            playerTeamLoadout2 = player2.teamLoadout;
        }

        private void Start()
        {
            InputManager.Instance?.SetPlayerActionMaps(ActionMaps.Battle);
            StartCoroutine(BattleState());
        }

        private IEnumerator BattleState()
        {
            TeamNames winner;
            playerTeamLoadout1.ResetSelection();
            playerTeamLoadout2.ResetSelection();

            yield return countdownUI.CountdownCoroutine();

            while (true)
            {
                bool player1HasBall = playerTeamLoadout1.GetSelectedLoadout()?.GetBallData();
                bool player2HasBall = playerTeamLoadout2.GetSelectedLoadout()?.GetBallData();
                
                if (!currentPlayerBall && player1HasBall)
                {
                    currentPlayerBall = ballSpawner.InstantiateBall(playerTeamLoadout1.GetSelectedLoadout(), player1.GetInputRelay(), TeamNames.Player);
                    playerTeamLoadout1.SelectNextLoadout();
                }

                if (!currentOppBall && player2HasBall)
                {
                    currentOppBall = ballSpawner.InstantiateBall(playerTeamLoadout2.GetSelectedLoadout(), player2.GetInputRelay(), TeamNames.Opp);
                    playerTeamLoadout2.SelectNextLoadout();
                }

                if (!currentPlayerBall && !player1HasBall) { winner = TeamNames.Opp; break; }
                if (!currentOppBall && !player2HasBall) { winner = TeamNames.Player; break; }

                yield return null;
            }
            
            Debug.Log($"Battle over! {winner} won!");
            OnBattleEnded?.Invoke(winner);
            
            yield return new WaitForSeconds(2.5f);
            SceneManager.LoadScene(nextSceneToLoad);
        }

        public void RestartBattle()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        
        public BattleBall GetCurrentPlayerBall() => currentPlayerBall;
        public BattleBall GetCurrentOppBall() => currentOppBall;
    }
}