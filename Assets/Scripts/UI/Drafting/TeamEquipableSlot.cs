using Balltallion.Players;
using Balltallion.Simulation.Abilities;
using UnityEngine;
using UnityEngine.UI;

namespace Balltallion.UI.Drafting
{
    public class TeamEquipableSlot : MonoBehaviour
    {
        [SerializeField] private int equipableSlotIdx;
        [SerializeField] private Image equipableIcon;
        
        private LocalPlayerSO player;
        private int ballSlotIdx;
        
        private BallLoadout trackedBallLoadout;
        
        public void BindToPlayer(LocalPlayerSO player, int ballSlotIdx)
        {
            this.player = player;
            this.ballSlotIdx = ballSlotIdx;
            
            if (trackedBallLoadout != null) trackedBallLoadout.OnLoadoutUpdated -= UpdateUI;
            trackedBallLoadout = player.teamLoadout.GetBallLoadout(ballSlotIdx);
            trackedBallLoadout.OnLoadoutUpdated += UpdateUI;
            UpdateUI();
        }
        
        private void OnEnable()
        {
            if (trackedBallLoadout != null) trackedBallLoadout.OnLoadoutUpdated += UpdateUI;
        }

        private void OnDisable()
        {
            if (trackedBallLoadout != null) trackedBallLoadout.OnLoadoutUpdated -= UpdateUI;
        }
        
        private void UpdateUI()
        {
            EquipableDataSO equipableData = trackedBallLoadout?.GetEquipableAtIdx(equipableSlotIdx);
            equipableIcon.sprite = equipableData?.icon;
            equipableIcon.enabled = equipableData;
        }
    }
}