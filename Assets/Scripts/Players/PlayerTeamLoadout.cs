using System;
using System.Collections.Generic;
using System.Linq;
using Balltallion.Simulation.Abilities;
using Balltallion.Simulation.Teams;
using UnityEngine;

namespace Balltallion.Players
{
    [Serializable]
    public class PlayerTeamLoadout
    {
        public event Action OnLoadoutUpdated;
        
        [SerializeField] private List<BallLoadout> ballLoadouts;

        private const int ballLimit = 3;
        private int selectionIdx = -1;

        public PlayerTeamLoadout()
        {
            ballLoadouts = new List<BallLoadout>(ballLimit);
            for (int i = 0; i < ballLimit; i++) ballLoadouts.Add(new BallLoadout());
        }
        
        public void DraftBall(BallDataSO ball, int inventoryIdx)
        {
            BallLoadout currentLoadout = GetSelectedLoadout();
            currentLoadout?.SetBall(ball, inventoryIdx);
            OnLoadoutUpdated?.Invoke();
        }
        
        public void RemoveBall(int inventoryIdx)
        {
            BallLoadout loadout = GetBallFromInventoryIdx(inventoryIdx);
            BallDataSO removedBall = loadout?.GetBallData();
            loadout?.Clear();
            if (removedBall != null) OnLoadoutUpdated?.Invoke();
        }

        public void EquipEquipable(EquipableDataSO equipable, int inventoryIdx)
        {
            BallLoadout currentLoadout = GetSelectedLoadout();
            if (currentLoadout.GetBallData() != null && currentLoadout.CanAddEquipable())
            {
                currentLoadout.AddEquipable(equipable, inventoryIdx);
            }
            OnLoadoutUpdated?.Invoke();
        }

        public void RemoveEquipable(int inventoryIdx)
        {
            BallLoadout currentLoadout = GetSelectedLoadout();
            currentLoadout.RemoveEquipable(inventoryIdx);
            OnLoadoutUpdated?.Invoke();
        }
        
        public void Clear()
        {
            foreach (BallLoadout loadout in ballLoadouts) loadout.Clear();
        }
        
        public BallLoadout GetBallLoadout(int idx) => ballLoadouts[idx];
        public BallLoadout GetBallFromInventoryIdx(int inventoryIdx) => ballLoadouts.FirstOrDefault(loadout => loadout.GetInventoryIdx() == inventoryIdx);
        public bool IsBallEquipped(int inventoryIdx) => ballLoadouts.Any(loadout => loadout.GetInventoryIdx() == inventoryIdx);

        public bool IsEquipableEquipped(int inventoryIdx)
        {
            foreach (BallLoadout loadout in ballLoadouts)
            {
                if (loadout.HasEquipableWithInventoryIdx(inventoryIdx)) return true;
            }

            return false;
        }
        
        public BallLoadout GetSelectedLoadout() => selectionIdx < ballLoadouts.Count ? ballLoadouts[selectionIdx] : null;
        public BallLoadout GetFirstOpenLoadout() => ballLoadouts.FirstOrDefault(loadout => !loadout.GetBallData());
        
        public BallLoadout GetNextLoadout() => ballLoadouts[++selectionIdx];
        public bool HasNextBall() => selectionIdx < ballLoadouts.Count - 1;
        public void ResetSelection() => selectionIdx = 0;
        public int GetCurrentSelectionIdx() => selectionIdx;
        public int GetUnfilledBallSlots() => ballLoadouts.Count(loadout => loadout.GetBallData() == null);

        public void SelectNextLoadout()
        {
            selectionIdx++;
            OnLoadoutUpdated?.Invoke();
        }
    }
}