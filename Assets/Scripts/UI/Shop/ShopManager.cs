using Balltallion.Players;
using Balltallion.UI.Components.Navigation;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

namespace Balltallion.UI.Shop
{
    public class ShopManager : MonoBehaviour
    {
        [SerializeField] private ShopDataSO shopData;
        [SerializeField] private LocalPlayerSO player1;
        [SerializeField] private LocalPlayerSO player2;
        
        [SerializeField, Scene] private string nextSceneToLoad;

        [Header("References")]
        [SerializeField] private NavigationManager navigationManager;
        [SerializeField] private Transform ballRack;
        [SerializeField] private Transform equipableRack;
        [SerializeField] private ShopEntrySlot shopEntrySlotPrefab;

        private Selectable defaultSelection;

        private void Awake()
        {
            GenerateItemSlots();
            navigationManager.SetDefaultSelectionForPlayer(player1, defaultSelection);
            navigationManager.SetDefaultSelectionForPlayer(player2, defaultSelection);
        }
        
        private void Start()
        {
            player1.SetReady(false);
            player1.SetCoins(shopData.firstPlayerCoins);
            
            player2.SetReady(false);
            player2.SetCoins(shopData.secondPlayerCoins);
        }

        private void GenerateItemSlots()
        {
            for (int i = 0; i < shopData.ballsToStock; i++)
            {
                ShopEntrySlot slot = Instantiate(shopEntrySlotPrefab, ballRack);
                slot.Initialize(shopData, ShopEntrySlot.EntryTypes.Balls);
                if (i == 0) defaultSelection = slot.GetComponentInChildren<Selectable>();
            }
            
            for (int i = 0; i < shopData.equipablesToStock; i++)
            {
                ShopEntrySlot slot = Instantiate(shopEntrySlotPrefab, equipableRack);
                slot.Initialize(shopData, ShopEntrySlot.EntryTypes.Equipables);
            }
        }
    }
}