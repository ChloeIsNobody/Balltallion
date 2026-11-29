using System.Collections;
using System.Collections.Generic;
using Balltallion.Players;
using Balltallion.UI.Components.Navigation;
using UnityEngine;
using UnityEngine.UI;

namespace Balltallion.UI.Drafting
{
    public class TeamSlotIndicator : MonoBehaviour
    {
        [SerializeField] private LocalPlayerSO player;
        
        [Header("Style")]
        [SerializeField] private int activePaletteIdx = 0;
        [SerializeField] private int inactivePaletteIdx = 0;
        [SerializeField] private float lerpSpeed = 10.0f;
        [SerializeField] private float bobAnimFrequency = 1.0f;
        [SerializeField] private float bobAnimAmplitude = 10.0f;
        
        [Header("References")]
        [SerializeField] private List<TeamBallSlot> teamSlots;
        [SerializeField] private RectTransform arrowTransform;
        [SerializeField] private Image arrowImage;

        private NavigationManager navigationManager;
        private bool isActive;

        private Transform targetTransform;
        private float bobAnimBlend;
        
        private void OnValidate()
        {
            arrowImage.color = player.GetColorFromPalette(activePaletteIdx);
        }

        private void Awake()
        {
            navigationManager = NavigationManager.Instance;
            SetActive(false);
        }

        private void Start()
        {
            MoveIndicator(0, true);
        }
        
        private void OnEnable()
        {
            navigationManager.OnPlayerTurnStarted += OnPlayerTurnStarted;
        }

        private void OnDisable()
        {
            navigationManager.OnPlayerTurnStarted -= OnPlayerTurnStarted;
        }

        private void OnPlayerTurnStarted(LocalPlayerSO activePlayer)
        {
            SetActive(player == activePlayer);
            MoveIndicator(player.teamLoadout.GetCurrentSelectionIdx());
        }

        private void Update()
        {
            transform.position = Vector3.Lerp(transform.position, targetTransform.position, Time.deltaTime * lerpSpeed);

            bobAnimBlend = Mathf.Lerp(bobAnimBlend, isActive ? 1.0f : 0.0f, Time.deltaTime * lerpSpeed);
            float bobValue = bobAnimBlend * bobAnimAmplitude * 0.5f * (1.0f + Mathf.Sin(Time.time * bobAnimFrequency * 2.0f * Mathf.PI));
            Vector2 arrowOffset = Vector2.down * bobValue;
            arrowTransform.localPosition = arrowOffset;
        }

        private void MoveIndicator(int targetSlotIdx, bool instant = false)
        {
            bool foundMatch = false;
            foreach (TeamBallSlot teamSlot in teamSlots)
            {
                if (teamSlot.GetSlotIdx() == targetSlotIdx)
                {
                    targetTransform = teamSlot.GetIndicatorTransform();
                    if (instant) transform.position = targetTransform.position;
                    foundMatch = true;
                }
            }
            
            arrowImage.enabled = foundMatch;
        }

        private void SetActive(bool value)
        {
            if (isActive == value) return;
            isActive = value;
            
            int paletteIdx = isActive ? activePaletteIdx : inactivePaletteIdx;
            arrowImage.color = player.GetColorFromPalette(paletteIdx);
        }
    }
}