using System;
using Balltallion.Players;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Balltallion.UI.Shop
{
    public class PlayerCoinDisplay : MonoBehaviour
    {
        [SerializeField] private LocalPlayerSO player;
        
        [Header("Style")]
        [SerializeField] private int activeBackgroundPaletteIdx;
        [SerializeField] private int inactiveBackgroundPaletteIdx;
        [SerializeField] private int outlinePaletteIdx;

        [Header("References")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Outline outline;
        [SerializeField] private TextMeshProUGUI nameLabel;
        [SerializeField] private TextMeshProUGUI coinLabel;
        
        private void OnValidate()
        {
            nameLabel.text = player.GetDisplayName();
            backgroundImage.color = player.GetColorFromPalette(activeBackgroundPaletteIdx);
            outline.effectColor = player.GetColorFromPalette(outlinePaletteIdx);
        }

        private void OnEnable()
        {
            player.OnCoinsChanged += OnPlayerCoinsChanged;
        }

        private void OnDisable()
        {
            player.OnCoinsChanged -= OnPlayerCoinsChanged;
        }

        private void OnPlayerCoinsChanged(int oldCoins, int newCoins)
        {
            coinLabel.text = newCoins.ToString();
        }
    }
}