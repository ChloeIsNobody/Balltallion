using Balltallion.Players;
using Balltallion.Simulation.Abilities;
using Balltallion.UI.Components.Navigation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Balltallion.UI.Drafting
{
    public class InventoryEquipableSlot : MonoBehaviour
    {
        [Header("Style")]
        [SerializeField] private int normalPaletteIdx = 0;
        [SerializeField] private int equippedPaletteIdx = 0;
        [SerializeField, Range(1.0f, 2.0f)] private float normalImageScale = 1.0f;
        [SerializeField, Range(1.0f, 2.0f)] private float equippedImageScale = 1.0f;
        
        [Header("References")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Image icon;
        [SerializeField] private Image lockIcon;
        [SerializeField] private Button button;
        [SerializeField] private GameObject equippedVisual;
        [SerializeField] private TextMeshProUGUI draftIndexLabel;
        [SerializeField] private TooltipHaver tooltipHaver;
        
        private int inventoryIdx;
        private int draftIdx = -1;
        private LocalPlayerSO owningPlayer;
        private PlayerTeamLoadout trackedTeam;
        private EquipableDataSO equipableData;
        
        private bool isEquipped;
        private bool isLocked;
        
        private void OnValidate()
        {
            icon.transform.localScale = normalImageScale * Vector3.one;
        }

        public void BindToPlayer(LocalPlayerSO player, int inventoryIdx)
        {
            owningPlayer = player;
            this.inventoryIdx = inventoryIdx;
            
            trackedTeam = owningPlayer.teamLoadout;
            trackedTeam.OnLoadoutUpdated += UpdateState;
            
            backgroundImage.color = owningPlayer.GetColorFromPalette(2);
            
            LoadEquipableData(owningPlayer.inventory.GetEquipableAtIdx(inventoryIdx));
        }

        private void OnEnable()
        {
            button.onClick.AddListener(OnButtonClicked);
            if (trackedTeam != null) trackedTeam.OnLoadoutUpdated += UpdateState; 
        }

        private void OnDisable()
        {
            button.onClick.RemoveAllListeners();
            if (trackedTeam != null) trackedTeam.OnLoadoutUpdated -= UpdateState;
        }
        private void OnButtonClicked()
        {
            if (equipableData == null) return;
            if (isLocked) return;
            
            if (!isEquipped)
            {
                trackedTeam.EquipEquipable(equipableData, inventoryIdx);
            }
            else
            {
                trackedTeam.RemoveEquipable(inventoryIdx);
            }
        }
        
        private void LoadEquipableData(EquipableDataSO equipableData)
        {
            this.equipableData = equipableData;
            icon.sprite = equipableData?.icon;
            icon.enabled = equipableData != null;
            tooltipHaver.SetTitle(equipableData?.displayName ?? "");
            tooltipHaver.SetDescription(equipableData?.tooltipDescription ?? "");
            tooltipHaver.enabled = equipableData != null;
        }
        
        private void UpdateState()
        {
            SetEquippedFlag(trackedTeam.IsEquipableEquipped(inventoryIdx));
            isLocked = draftIdx != -1 && draftIdx != trackedTeam.GetCurrentSelectionIdx();
            lockIcon.gameObject.SetActive(isLocked);
        }

        private void SetEquippedFlag(bool value)
        {
            if (isEquipped == value) return;
            isEquipped = value;
            equippedVisual.SetActive(value);
            
            draftIdx = value ? trackedTeam.GetCurrentSelectionIdx() : -1;
            draftIndexLabel.text = $"{draftIdx+1}";
            
            float scale = value ? equippedImageScale : normalImageScale;
            icon.transform.localScale = scale * Vector3.one;
            
            int paletteIdx = value ? equippedPaletteIdx : normalPaletteIdx;
            backgroundImage.color = owningPlayer.GetColorFromPalette(paletteIdx);
        } 
    }
}