using System;
using Balltallion.Players;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Balltallion.UI.Components
{
    public class LockInTimer : MonoBehaviour
    {
        public event Action OnTimerCompleted;
        
        [SerializeField] private int timerDuration;
        
        [Header("Style")]
        [SerializeField] private int backgroundPaletteIdx = 0;
        [SerializeField] private int progressBarPaletteIdx = 0;

        [Header("References")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Image progressBarImage;
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private Outline outline;
        
        private LocalPlayerSO targetPlayer;

        private float timeRemaining;
        private bool isTimerPaused = false;

        private void Update()
        {
            if (!isTimerPaused && timeRemaining > 0.0f)
            {
                timeRemaining -= Time.deltaTime;
                if (timeRemaining <= 0.0f) OnTimerCompleted?.Invoke();
            }
            
            progressBarImage.fillAmount = Mathf.Clamp01(timeRemaining / timerDuration);
            timerText.text = $"{Mathf.CeilToInt(timeRemaining)}";
        }

        public void StartTimerForPlayer(LocalPlayerSO newTargetPlayer)
        {
            targetPlayer = newTargetPlayer;
            backgroundImage.color = targetPlayer.GetColorFromPalette(backgroundPaletteIdx);
            outline.effectColor = targetPlayer.GetColorFromPalette(backgroundPaletteIdx);
            progressBarImage.color = targetPlayer.GetColorFromPalette(progressBarPaletteIdx);
            timeRemaining = timerDuration;
            isTimerPaused = false;
        }
        
        public void PauseTimer() => isTimerPaused = true;
        public void ResumeTimer() => isTimerPaused = false;
    }
}