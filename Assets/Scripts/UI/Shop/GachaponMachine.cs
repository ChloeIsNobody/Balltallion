using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Balltallion.UI.Shop
{
    public class GachaponMachine : MonoBehaviour
    {
        public event Action OnUsed;
        
        [Header("References")]
        [SerializeField] private Button button;
        [SerializeField] private TextMeshProUGUI gachaponLabel;
        [SerializeField] private TextMeshProUGUI priceLabel;
        [SerializeField] private Image legendaryPrizeIcon;
        [SerializeField] private Image gachaponImage;
        [SerializeField] private TextMeshProUGUI outOfOrderLabel;
        [SerializeField] private GameObject statsPanel;
        
        private ShopDataSO shopData;
        private int capsulesRemaining;
        private int legendaryPrizesRemaining;
        private int ballPrizesRemaining;
        private int equipablePrizesRemaining;
        
        private ShopEntry legendaryPrize;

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
            UpdateGachaponUI();
        }

        private void OnEnable()
        {
            button.onClick.AddListener(UseGachapon);
        }

        private void OnDisable()
        {
            button.onClick.RemoveAllListeners();
        }

        private void UseGachapon()
        {
            ShopEntry prize = GetCapsule();
            Debug.Log($"You got a {prize?.GetName() ?? "NOTHING :("}!");
            UpdateGachaponUI();
            OnUsed?.Invoke();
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
            gachaponLabel.text = $"Capsules: {capsulesRemaining}" +
                                 $"\nBall Prizes: {ballPrizesRemaining}" +
                                 $"\nCommon Prizes: {equipablePrizesRemaining}";
            legendaryPrizeIcon.enabled = legendaryPrizesRemaining > 0;
            legendaryPrizeIcon.sprite = legendaryPrize.GetIcon();
            
            bool isOutOfOrder = IsOutOfOrder();
            button.interactable = !isOutOfOrder;
            outOfOrderLabel.enabled = isOutOfOrder;
            gachaponImage.color = isOutOfOrder ? new Color(0.8f, 0.8f, 0.8f, 1.0f) : Color.white;
            statsPanel.SetActive(!isOutOfOrder);
        }

        private bool IsOutOfOrder() => capsulesRemaining <= 0 || legendaryPrizesRemaining <= 0;
    }
}