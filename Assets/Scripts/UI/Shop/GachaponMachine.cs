using System;
using System.Collections.Generic;
using Balltallion.Players;
using Balltallion.UI.Components.Navigation;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Balltallion.UI.Shop
{
    public class GachaponMachine : MonoBehaviour
    {
        public event Action OnUsed;

        [Header("Style")]
        [SerializeField] private Sprite regularCapsule;
        [SerializeField] private float regularAnimSpeed;
        [SerializeField] private float regularScale;
        
        [SerializeField] private Sprite legendaryCapsule;
        [SerializeField] private float legendaryAnimSpeed;
        [SerializeField] private float legendaryScale;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioResource gachaponFailSound;
        [SerializeField] private AudioResource gachaponSuccessSound;
        
        [Header("References")]
        [SerializeField] private Button button;
        [SerializeField] private TextMeshProUGUI prizesLabel;
        [SerializeField] private TextMeshProUGUI priceLabel;
        [SerializeField] private TextMeshProUGUI capsulesLabel;
        [SerializeField] private TextMeshProUGUI outOfOrderLabel;
        [SerializeField] private TextMeshProUGUI percentageLabel;
        [SerializeField] private Image legendaryPrizeIcon;
        [SerializeField] private Image gachaponImage;
        [SerializeField] private GameObject statsPanel;
        [SerializeField] private Animator prizeAnimator;
        [SerializeField] private Image prizeItemImage;
        [SerializeField] private Image prizeCapsuleImage;
        [SerializeField] private TooltipHaver tooltipHaver;
        
        private ShopDataSO shopData;
        private int capsulesRemaining;
        private int legendaryPrizesRemaining;
        private int ballPrizesRemaining;
        private int equipablePrizesRemaining;
        
        private ShopEntry legendaryPrize;
        private int price;

        private enum RewardTypes
        {
            LegendaryEquipable,
            Ball,
            CommonEquipable,
            Nothing,
        }
        
        public void Initialize(ShopDataSO shopData)
        {
            this.shopData = shopData;
            capsulesRemaining = shopData.gachaponCapsules;
            legendaryPrizesRemaining = shopData.legendaryPrizeCount;
            ballPrizesRemaining = shopData.ballPrizes;
            equipablePrizesRemaining = shopData.commonEquipablePrizes;
            legendaryPrize = shopData.GetEquipableEntryOfRarity(ShopRarities.Legendary);
            price = shopData.gachaponStartPrice;
            UpdateGachaponUI();
        }

        private void OnEnable()
        {
            button.onClick.AddListener(TryUseGachapon);
        }

        private void OnDisable()
        {
            button.onClick.RemoveAllListeners();
        }

        private void TryUseGachapon()
        {
            ShopEntry prize = GetCapsule();
            LocalPlayerSO currentPlayer = NavigationManager.Instance.GetCurrentPlayer();
            bool canAfford = currentPlayer.GetCoins() >= price;
            if (canAfford)
            {
                currentPlayer.RemoveCoins(price);
                currentPlayer.inventory.AddShopEntry(prize);
                price += shopData.gachaponPriceIncrease;
                UpdateGachaponUI();
                OnUsed?.Invoke();
                PlayPrizeAnimation(prize);
            }
        }

        private void PlayPrizeAnimation(ShopEntry prize)
        {
            bool isLegendary = prize?.GetRarity() == ShopRarities.Legendary;
                
            prizeItemImage.sprite = prize?.GetIcon();
            prizeItemImage.gameObject.SetActive(prize != null);
                
            Sprite capsuleSprite = isLegendary ? legendaryCapsule : regularCapsule;
            prizeCapsuleImage.sprite = capsuleSprite;
                
            float animSpeed = isLegendary ? legendaryAnimSpeed : regularAnimSpeed;
            float scale = isLegendary ? legendaryScale : regularScale;
            prizeAnimator.speed = animSpeed;
            prizeAnimator.transform.localScale = Vector3.one * scale;
            prizeAnimator.Play("Prize", 0, 0.0f);

            if (isLegendary)
            {
                audioSource.resource = gachaponSuccessSound;
                audioSource.Play();
            }
            else
            {
                audioSource.resource = gachaponFailSound;
                audioSource.Play();
            }
        }
        
        public ShopEntry GetCapsule()
        {
            if (capsulesRemaining <= 0) return null;
            
            RewardTypes rewardType = DetermineCapsuleRewardType();
            
            capsulesRemaining--;
            
            if (rewardType == RewardTypes.Nothing) return null;
            if (rewardType == RewardTypes.LegendaryEquipable)
            {
                legendaryPrizesRemaining--;
                return legendaryPrize;
            }

            if (rewardType == RewardTypes.Ball)
            {
                ballPrizesRemaining--;
                return shopData.GetRandomBallEntry();
            }

            if (rewardType == RewardTypes.CommonEquipable)
            {
                equipablePrizesRemaining--;
                return shopData.GetEquipableEntryOfRarity(ShopRarities.Common);
            }

            return null;
        }

        private RewardTypes DetermineCapsuleRewardType()
        {
            float legendaryChance = (float)legendaryPrizesRemaining / capsulesRemaining;
            float ballChance = (float)ballPrizesRemaining / capsulesRemaining;
            float commonChance = (float)equipablePrizesRemaining / capsulesRemaining;
            
            List<(RewardTypes, float)> cumulativeProbabilities = new()
            {
                (RewardTypes.LegendaryEquipable, legendaryChance),
                (RewardTypes.Ball, legendaryChance + ballChance),
                (RewardTypes.CommonEquipable, legendaryChance + ballChance + commonChance),
            };
            
            float randomValue = Random.value;
            foreach ((RewardTypes, float) entry in cumulativeProbabilities)
            {
                if (randomValue <= entry.Item2) return entry.Item1;
            }

            return RewardTypes.Nothing;
        }

        private void UpdateGachaponUI()
        {
            prizesLabel.text = $"Ball Prizes: {ballPrizesRemaining}" +
                               $"\nCommon Prizes: {equipablePrizesRemaining}";
            legendaryPrizeIcon.enabled = legendaryPrizesRemaining > 0;
            legendaryPrizeIcon.sprite = legendaryPrize.GetIcon();

            capsulesLabel.text = capsulesRemaining.ToString();
            percentageLabel.text = $"{(100 * (float)1 / capsulesRemaining):F1}%";
            
            bool isOutOfOrder = IsOutOfOrder();
            percentageLabel.enabled = !isOutOfOrder;
            capsulesLabel.enabled = !isOutOfOrder;
            button.interactable = !isOutOfOrder;
            outOfOrderLabel.enabled = isOutOfOrder;
            gachaponImage.color = isOutOfOrder ? new Color(0.8f, 0.8f, 0.8f, 1.0f) : Color.white;
            statsPanel.SetActive(!isOutOfOrder);
            priceLabel.text = price.ToString();
            
            UpdateTooltip();
        }
        
        private void UpdateTooltip()
        {
            tooltipHaver.enabled = !IsOutOfOrder() && legendaryPrize != null;
            tooltipHaver.SetTitle(legendaryPrize?.GetName() ?? "");
            tooltipHaver.SetDescription(legendaryPrize?.GetDescription() ?? "");
        }

        private bool IsOutOfOrder() => capsulesRemaining <= 0 || legendaryPrizesRemaining <= 0;
    }
}