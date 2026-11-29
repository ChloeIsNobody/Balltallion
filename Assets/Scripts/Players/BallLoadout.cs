using System;
using System.Collections.Generic;
using System.Linq;
using Balltallion.Simulation.Abilities;
using Balltallion.Simulation.Teams;
using UnityEngine;

namespace Balltallion.Players
{
    [Serializable]
    public class BallLoadout
    {
        public event Action OnLoadoutUpdated;
        
        [SerializeField] private BallDataSO ball;
        [SerializeField] private List<EquipableDataSO> equipables;
        private List<int> equipableInventoryIds;
        private int inventoryIdx = -1;

        private const int equipableLimit = 3;

        public BallLoadout(BallDataSO ballData = null, List<EquipableDataSO> equipables = null)
        {
            ball = ballData;
            this.equipables = equipables ?? new List<EquipableDataSO>();
            equipableInventoryIds = new List<int>();
        }

        public void Clear()
        { 
            equipables.Clear();
            equipableInventoryIds.Clear();
            inventoryIdx = -1;
            SetBall(null);
        }

        public void SetBall(BallDataSO newBall, int inventoryIdx = -1)
        {
            ball = newBall;
            this.inventoryIdx = inventoryIdx;
            OnLoadoutUpdated?.Invoke();
        }

        public void AddEquipable(EquipableDataSO equipable, int inventoryIdx)
        {
            if (!CanAddEquipable()) return;
            equipables.Add(equipable);
            equipableInventoryIds.Add(inventoryIdx);
            OnLoadoutUpdated?.Invoke();
        }

        public void RemoveEquipable(int inventoryIdx)
        {
            int equipableIdx = equipableInventoryIds.FindIndex(idx => idx == inventoryIdx);
            if (equipableIdx != -1)
            {
                equipables.RemoveAt(equipableIdx);
                equipableInventoryIds.RemoveAt(equipableIdx);
            }
            OnLoadoutUpdated?.Invoke();
        }
        
        public BallDataSO GetBallData() => ball;
        public int GetInventoryIdx() => inventoryIdx;
        public bool CanAddEquipable() => equipables.Count < equipableLimit;
        public IReadOnlyList<EquipableDataSO> GetEquipables() => equipables;
        public EquipableDataSO GetEquipableAtIdx(int idx) => idx > equipables.Count - 1 ? null : equipables[idx];
        public bool HasEquipableWithInventoryIdx(int targetIdx) => equipableInventoryIds.Any(idx => idx == targetIdx);
    }
}