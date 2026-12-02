using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

namespace Balltallion.UI.Shop
{
    [CreateAssetMenu(menuName = "Balltallion/ShopData", fileName = "New ShopData")]
    public class ShopDataSO : ScriptableObject
    {
        [Header("Shop Layout")] [HorizontalLine(color: EColor.Gray, height: 1.5f)]
        [SerializeField] public int ballsToStock = 4;
        [SerializeField] public int equipablesToStock = 4;
        [SerializeField] public bool restockOnPurchase = true;
        [SerializeField, ReadOnly] private float commonBalls;
        [SerializeField, ReadOnly] private float rareBalls;
        [SerializeField, ReadOnly] private float legendaryBalls;
        [SerializeField] private List<BallShopEntry> ballEntries;
        [SerializeField, ReadOnly] private float commonEquipables;
        [SerializeField, ReadOnly] private float rareEquipables;
        [SerializeField, ReadOnly] private float legendaryEquipables;
        [SerializeField] private List<EquipableShopEntry> equipableEntries;
        
        [Header("Rarity Definitions")]
        [HorizontalLine(color: EColor.Gray, height:1.5f)]
        [SerializeField] private int commonSpawnWeight = 0;
        [SerializeField] private int rareSpawnWeight = 0;
        [SerializeField] private int legendarySpawnWeight = 0;
        [HorizontalLine(color: EColor.Gray, height:0.5f)]
        [SerializeField, ReadOnly] private float commonChance;
        [SerializeField, ReadOnly] private float rareChance;
        [SerializeField, ReadOnly] private float legendaryChance;

        private void OnValidate()
        {
            CalculateRarityChances();
            CountBalls();
            CountEquipables();
        }

        private void CountBalls()
        {
            commonBalls = 0;
            rareBalls = 0;
            legendaryBalls = 0;

            foreach (BallShopEntry entry in ballEntries)
            {
                if (entry.GetRarity() == ShopRarities.Common) commonBalls++;
                if (entry.GetRarity() == ShopRarities.Rare) rareBalls++;
                if (entry.GetRarity() == ShopRarities.Legendary) legendaryBalls++;
            }
        }

        private void CountEquipables()
        {
            commonEquipables = 0;
            rareEquipables = 0;
            legendaryEquipables = 0;

            foreach (EquipableShopEntry entry in equipableEntries)
            {
                if (entry.GetRarity() == ShopRarities.Common) commonEquipables++;
                if (entry.GetRarity() == ShopRarities.Rare) rareEquipables++;
                if (entry.GetRarity() == ShopRarities.Legendary) legendaryEquipables++;
            }
        }
        
        private void CalculateRarityChances()
        {
            int totalWeight = commonSpawnWeight + rareSpawnWeight + legendarySpawnWeight;
            commonChance = totalWeight != 0 ? (float)commonSpawnWeight / totalWeight : 0;
            rareChance = totalWeight != 0 ? (float)rareSpawnWeight / totalWeight : 0;
            legendaryChance = totalWeight != 0 ? (float)legendarySpawnWeight / totalWeight : 0;
        }
    }
}
