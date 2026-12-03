using System.Collections.Generic;
using Balltallion.Simulation.Abilities;
using NaughtyAttributes;
using UnityEngine;

namespace Balltallion.UI.Shop
{
    [CreateAssetMenu(menuName = "Balltallion/ShopData", fileName = "New ShopData")]
    public class ShopDataSO : ScriptableObject
    {
        [SerializeField] public int firstPlayerCoins = 50;
        [SerializeField] public int secondPlayerCoins = 50;
        
        [Header("Shop Layout")] [HorizontalLine(color: EColor.Gray, height: 1.5f)]
        [SerializeField] public int ballsToStock = 4;
        [SerializeField] public int equipablesToStock = 4;
        [SerializeField] public bool restockOnPurchase = true;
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

        [Header("Gachapon")]
        [SerializeField] public int gachaponCapsules;
        [SerializeField] public int legendaryPrizeCount;
        [SerializeField] public int ballPrizes;
        [SerializeField] public int commonEquipablePrizes;
        [SerializeField] public int gachaponStartPrice;
        [SerializeField] public int gachaponPriceIncrease;
        
        private void OnValidate()
        {
            CalculateRarityChances();
            CountEquipableRarities();
        }

        public BallShopEntry GetBallEntry(int index) => ballEntries[index % ballEntries.Count];
        public BallShopEntry GetRandomBallEntry() => ballEntries[Random.Range(0, ballEntries.Count)];
        
        public EquipableShopEntry GetRandomEquipableEntry()
        {
            ShopRarities rarity = GetRandomRarity();
            return GetEquipableEntryOfRarity(rarity);
        }

        public EquipableShopEntry GetEquipableEntryOfRarity(ShopRarities rarity)
        {
            List<EquipableShopEntry> matches = equipableEntries.FindAll(entry => entry.GetRarity() == rarity);
            while (matches.Count == 0)
            {
                if (rarity == ShopRarities.Common) return null;
                rarity--;
                matches = equipableEntries.FindAll(entry => entry.GetRarity() == rarity);
            }
            return matches[Random.Range(0, matches.Count)];
        }

        private ShopRarities GetRandomRarity()
        {
            List<(ShopRarities, float)> cumulativeProbabilities = new()
            {
                (ShopRarities.Common, commonChance),
                (ShopRarities.Rare, commonChance + rareChance),
                (ShopRarities.Legendary, commonChance + rareChance + legendaryChance)
            };

            float randomValue = Random.value;
            foreach ((ShopRarities, float) entry in cumulativeProbabilities)
            {
                if (randomValue <= entry.Item2) return entry.Item1;
            }
            
            return ShopRarities.Common;
        }

        private void CountEquipableRarities()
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
