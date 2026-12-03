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
        
        public int GetPrice() => price;
        public abstract ShopRarities GetRarity();
        public abstract string GetName();
        public abstract string GetDescription();
        public abstract Sprite GetIcon();
    }

    [Serializable]
    public class BallShopEntry : ShopEntry
    {
        [SerializeField] private BallDataSO data;
        
        public override Sprite GetIcon() => data.ballSprite;
        public BallDataSO GetBallData() => data;
        public override string GetName() => data.displayName;
        public override string GetDescription() => data.tooltipDescription;

        public override ShopRarities GetRarity() => ShopRarities.None;
    }
    
    [Serializable]
    public class EquipableShopEntry : ShopEntry
    {
        [SerializeField] private ShopRarities rarity;
        [SerializeField] private EquipableDataSO data;
        
        public override Sprite GetIcon() => data.icon;
        public EquipableDataSO GetEquipableData() => data;
        public override string GetName() => data.displayName;
        public override string GetDescription() => data.tooltipDescription;

        public override ShopRarities GetRarity() => rarity;
    }

    public enum ShopRarities
    {
        None,
        Common,
        Rare,
        Legendary,
    }
}