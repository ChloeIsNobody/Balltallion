using System;
using Balltallion.Players;
using Balltallion.UI.Components.Navigation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Balltallion.UI.Shop
{
    public class PlayerCoinDisplay : MonoBehaviour
    {
        [SerializeField] private LocalPlayerSO player;
        
        [Header("Style")]
        [SerializeField] private int backgroundPaletteIdx;
        [SerializeField] private int outlinePaletteIdx;

        [Header("References")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Outline outline;
        [SerializeField] private TextMeshProUGUI nameLabel;
        [SerializeField] private TextMeshProUGUI coinLabel;
        [SerializeField] private Image darkFadeImage;

        private NavigationManager navigationManager;

        private void Awake()
        {
            navigationManager = NavigationManager.Instance;
        }
        
        private void OnValidate()
        {
            nameLabel.text = player.GetDisplayName();
            backgroundImage.color = player.GetColorFromPalette(backgroundPaletteIdx);
            outline.effectColor = player.GetColorFromPalette(outlinePaletteIdx);
        }

        private void OnEnable()
        {
            player.OnCoinsChanged += OnPlayerCoinsChanged;
            navigationManager.OnPlayerTurnStarted += OnPlayerTurnStarted;
        }

        private void OnDisable()
        {
            player.OnCoinsChanged -= OnPlayerCoinsChanged;
            navigationManager.OnPlayerTurnStarted -= OnPlayerTurnStarted;
        }

        private void OnPlayerCoinsChanged(int oldCoins, int newCoins)
        {
            coinLabel.text = newCoins.ToString();
        }

        private void OnPlayerTurnStarted(LocalPlayerSO activePlayer)
        {
            float alpha = player == activePlayer ? 0.0f : 0.8f;
            darkFadeImage.color = new Color(0.0f, 0.0f, 0.0f, alpha);
        }
    }
}