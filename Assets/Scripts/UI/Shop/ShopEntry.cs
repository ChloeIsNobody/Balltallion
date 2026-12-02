using System;
using Balltallion.Simulation.Abilities;
using Balltallion.Simulation.Teams;
using UnityEngine;

namespace Balltallion.UI.Shop
{
    [Serializable]
    public abstract class ShopEntry
    {
        [SerializeField] private int price;
        [SerializeField] private ShopRarities rarity;
        
        public int GetPrice() => price;
        public ShopRarities GetRarity() => rarity;
    }

    [Serializable]
    public class BallShopEntry : ShopEntry
    {
        [SerializeField] private BallDataSO data;
        
        public Sprite GetIcon() => data.ballSprite;
    }
    
    [Serializable]
    public class EquipableShopEntry : ShopEntry
    {
        [SerializeField] private EquipableDataSO data;
        
        public Sprite GetIcon() => data.icon;
    }

    public enum ShopRarities
    {
        Common,
        Rare,
        Legendary,
    }
}