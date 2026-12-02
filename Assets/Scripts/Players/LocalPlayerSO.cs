using System;
using System.Collections.Generic;
using Balltallion.Input;
using Balltallion.UI.Shop;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Balltallion.Players
{
    [CreateAssetMenu(menuName = "Balltallion/Input/LocalPlayer", fileName = "LocalPlayer")]
    public class LocalPlayerSO : ScriptableObject
    {
        public event Action OnConnected;
        public event Action OnDisconnected;
        public event Action OnReadied;
        public event Action OnUnreadied;
        public event Action<int, int> OnCoinsChanged;
        
        [Header("Debugging")]
        [HorizontalLine(color: EColor.Gray, height:1.5f)]
        [SerializeField] private bool logToConsole;
        
        [Header("Data")]
        [HorizontalLine(color: EColor.Gray, height:1.5f)]
        [SerializeField] private string displayName;
        [SerializeField] private int playerNumber;
        [InfoBox("Read Only. Do not modify these mid-game!", EInfoBoxType.Warning)]
        [SerializeField] private int coins;
        [SerializeField] private int inventoryBallCapacity = 8;
        [SerializeField] private int inventoryEquipableCapacity = 16;
        
        [Space]
        [SerializeField] public PlayerInventory inventory;
        [SerializeField] public PlayerTeamLoadout teamLoadout;
        
        [Header("Style")]
        [HorizontalLine(color: EColor.Gray, height:1.5f)]
        [SerializeField] private Color teamColor;
        [SerializeField] private List<Color> colorPalette;
        [SerializeField] private Material backgroundMaterial;
        
        [Header("References")]
        [HorizontalLine(color: EColor.Gray, height:1.5f)]
        [SerializeField] private PlayerInputRelaySO inputRelay;
        
        private bool isConnected;
        private bool isReady;
        
        private void OnEnable()
        {
            ResetState();
        }

        private void OnDisable()
        {
            ResetState();
        }

        private void ResetState()
        {
            Disconnect();
            isReady = false;
        }

        public void Connect(PlayerInput newPlayerInput)
        {
            if (isConnected || !newPlayerInput) return;
            if (logToConsole) Debug.Log($"{displayName} connected!");
            
            inputRelay.Connect(newPlayerInput);
            inputRelay.displayName = displayName;
            inputRelay.OnReadyTriggered += ReadyPressed;
            inputRelay.OnLeaveTriggered += LeavePressed;

            inventory = new PlayerInventory(inventoryBallCapacity, inventoryEquipableCapacity);
            teamLoadout = new PlayerTeamLoadout();
            SetCoins(0);
            
            isConnected = true;
            isReady = false;
            OnConnected?.Invoke();
        }

        public void Disconnect()
        {
            if (!isConnected) return;
            if (logToConsole) Debug.Log($"{displayName} disconnected!");
            
            inputRelay.Disconnect();
            inputRelay.OnReadyTriggered -= ReadyPressed;
            inputRelay.OnLeaveTriggered -= LeavePressed;

            inventory = null;
            teamLoadout = null;
            SetCoins(0);
            
            isConnected = false;
            isReady = false;
            OnDisconnected?.Invoke();
        }

        public void ReadyPressed()
        {
            isReady = !isReady;
            if (isReady) OnReadied?.Invoke();
            else OnUnreadied?.Invoke();
        }
        public void SetReady(bool ready) => isReady = ready;

        public void LeavePressed()
        {
            Disconnect();
        }

        public bool TryPurchaseItem(ShopEntry shopEntry)
        {
            if (coins < shopEntry.GetPrice()) return false;

            RemoveCoins(shopEntry.GetPrice());
            switch (shopEntry)
            {
                case BallShopEntry ballShopEntry:
                    inventory.AddBall(ballShopEntry.GetBallData());
                    break;
                case EquipableShopEntry equipableShopEntry:
                    inventory.AddEquipable(equipableShopEntry.GetEquipableData());
                    break;
            }
            
            return true;
        }

        public void AddCoins(int amount)
        {
            int oldCoins = coins;
            coins += amount;
            OnCoinsChanged?.Invoke(oldCoins, coins);
        }

        public void RemoveCoins(int amount)
        {
            int oldCoins = coins;
            coins = Mathf.Max(0, coins - amount);
            OnCoinsChanged?.Invoke(oldCoins, coins);
        }

        public void SetCoins(int newCoins)
        {
            int oldCoins = coins;
            coins = newCoins;
            OnCoinsChanged?.Invoke(oldCoins, coins);
        }
        
        public int GetCoins() => coins;
        
        public PlayerInputRelaySO GetInputRelay() => inputRelay;
        public int GetPlayerID() => playerNumber;
        public string GetDisplayName() => displayName;
        public Color GetColorFromPalette(int colorIdx) => colorPalette[colorIdx];
        public Material GetBackgroundMaterial() => backgroundMaterial;
        public bool IsConnected() => isConnected;
        public bool IsReady() => isReady;
    }
}