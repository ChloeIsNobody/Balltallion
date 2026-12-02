using Balltallion.Players;
using Balltallion.UI.Components.Navigation;
using NaughtyAttributes;
using UnityEngine;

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
        
        private void Start()
        {
            player1.SetReady(false);
            player1.SetCoins(shopData.firstPlayerCoins);
            
            player2.SetReady(false);
            player2.SetCoins(shopData.secondPlayerCoins);
        }
    }
}