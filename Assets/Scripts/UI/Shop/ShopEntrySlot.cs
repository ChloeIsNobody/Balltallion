using System;
using Balltallion.Players;
using Balltallion.UI.Components.Navigation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Balltallion.UI.Shop
{
    public class ShopEntrySlot : MonoBehaviour
    {
        public event Action OnPurchaseSuccess;
        public event Action OnPurchaseFailure;
        
        [Header("Style")]
        [SerializeField] private float ballIconScale = 1.4f;
        [SerializeField] private float equipableIconScale = 1.25f;
        
        [Header("References")]
        [SerializeField] private Image iconImage;
        [SerializeField] private GameObject priceTag;
        [SerializeField] private TextMeshProUGUI priceLabel;
        [SerializeField] private Button button;
        [SerializeField] private TooltipHaver tooltipHaver;

        private ShopDataSO shopData;
        private ShopEntry shopEntry;
        private EntryTypes entryType;
        private int firstStockIdx;
        private int numStocks;

        public enum EntryTypes
        {
            Balls,
            Equipables,
        }
        
        public void Initialize(ShopDataSO shopData, EntryTypes entryType, int firstStockIdx = 0)
        {
            this.shopData = shopData;
            this.entryType = entryType;
            this.firstStockIdx = firstStockIdx;
            float iconScale = entryType == EntryTypes.Balls ? ballIconScale : equipableIconScale;
            iconImage.transform.localScale = iconScale * Vector3.one;
            StockNewItem();
        }
        
        private void OnEnable() => button.onClick.AddListener(OnButtonClicked);
        private void OnDisable() => button.onClick.RemoveAllListeners();

        public void OnButtonClicked()
        {
            LocalPlayerSO currentPlayer = NavigationManager.Instance.GetCurrentPlayer();
            bool success = currentPlayer.TryPurchaseItem(shopEntry);
            if (success)
            {
                if (shopData.restockOnPurchase) StockNewItem();
                else ClearItem();
                OnPurchaseSuccess?.Invoke();
            }
            else OnPurchaseFailure?.Invoke();
        }

        private void StockNewItem()
        {
            switch (entryType)
            {
                case EntryTypes.Balls:
                    LoadShopEntry(numStocks == 0
                        ? shopData.GetBallEntry(firstStockIdx)
                        : shopData.GetRandomBallEntry());
                    break;
                case EntryTypes.Equipables:
                    LoadShopEntry(shopData.GetRandomEquipableEntry());
                    break;
            }
            
            numStocks++;
        }

        private void ClearItem()
        {
            LoadShopEntry(null);
        }
        
        private void LoadShopEntry(ShopEntry shopEntry)
        {
            this.shopEntry = shopEntry;
            iconImage.sprite = shopEntry?.GetIcon();
            iconImage.enabled = shopEntry != null;
            priceLabel.text = shopEntry?.GetPrice().ToString();
            priceTag.SetActive(shopEntry != null);
            UpdateTooltip();
        }

        private void UpdateTooltip()
        {
            tooltipHaver.SetTitle(shopEntry?.GetName() ?? "");
            tooltipHaver.SetDescription(shopEntry?.GetDescription() ?? "");
            tooltipHaver.enabled = shopEntry != null;
        }
    }
}