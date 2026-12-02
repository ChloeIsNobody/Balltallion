using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Balltallion.UI.Shop
{
    public class ShopEntrySlot : MonoBehaviour
    {
        [Header("Style")]
        [SerializeField] private float ballIconScale = 1.4f;
        [SerializeField] private float equipableIconScale = 1.25f;
        
        [Header("References")]
        [SerializeField] private Image iconImage;
        [SerializeField] private GameObject priceTag;
        [SerializeField] private TextMeshProUGUI priceLabel;

        private ShopDataSO shopData;
        private ShopEntry shopEntry;
        private EntryTypes entryType;

        public enum EntryTypes
        {
            Balls,
            Equipables,
        }
        
        public void Initialize(ShopDataSO shopData, EntryTypes entryType)
        {
            this.shopData = shopData;
            this.entryType = entryType;
            float iconScale = entryType == EntryTypes.Balls ? ballIconScale : equipableIconScale;
            iconImage.transform.localScale = iconScale * Vector3.one;
            StockNewItem();
        }

        public void StockNewItem()
        {
            switch (entryType)
            {
                case EntryTypes.Balls:
                    LoadShopEntry(shopData.GetRandomBallEntry());
                    break;
                case EntryTypes.Equipables:
                    LoadShopEntry(shopData.GetRandomEquipableEntry());
                    break;
            }
        }

        public void ClearItem()
        {
            LoadShopEntry(null);
        }
        
        public void LoadShopEntry(ShopEntry shopEntry)
        {
            this.shopEntry = shopEntry;
            iconImage.sprite = shopEntry?.GetIcon();
            iconImage.enabled = shopEntry != null;
            priceLabel.text = shopEntry?.GetPrice().ToString();
            priceTag.SetActive(shopEntry != null);
        }
    }
}