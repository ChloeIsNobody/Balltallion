using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Balltallion.UI.Components.Navigation
{
    public class NavigationPointer : MonoBehaviour
    {
        [SerializeField] private NavigationManager navigationManager;
        [SerializeField] private Image crosshairImage;
        [SerializeField] private float paddingX;
        [SerializeField] private float paddingY;
        [SerializeField] private float lerpSpeed = 1.0f;

        [Header("Tooltip")]
        [SerializeField] private GameObject tooltipObject;
        [SerializeField] private TextMeshProUGUI tooltipTitle;
        [SerializeField] private TextMeshProUGUI tooltipDescription;
        
        private RectTransform rectTransform;
        
        private Selectable targetSelectable;
        
        private LerpState targetLerpState;
        private LerpState oldLerpState;
        private float lerpVal; // 0: old, 1: target
        private struct LerpState
        {
            public Vector2 position;
            public Vector2 size;
        }

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
        }

        private void OnEnable()
        {
            navigationManager.OnObjectSelected += UpdateTargetSelectable;
        }

        private void OnDisable()
        {
            navigationManager.OnObjectSelected -= UpdateTargetSelectable;
        }

        private void Update()
        {
            crosshairImage.enabled = targetSelectable;
            LerpPointer();
        }

        private void UpdateTargetSelectable(Selectable newSelectable)
        {
            if (newSelectable == targetSelectable) return;
            if (!newSelectable)
            {
                targetSelectable = null;
                return;
            }
            
            Selectable oldSelectable = targetSelectable;
            targetSelectable = newSelectable;
                
            oldLerpState = GetCurrentLerpState();
            targetLerpState = new LerpState
            {
                position = GetSelectablePosition(newSelectable),
                size = GetSelectableSize(newSelectable)
            };
            if (!oldSelectable) oldLerpState = targetLerpState;
            
            lerpVal = 0.0f;
            UpdateTooltip();
        }

        private void UpdateTooltip()
        {
            TooltipHaver tooltipHaver = targetSelectable?.GetComponent<TooltipHaver>();
            bool hasTooltip = tooltipHaver;
            tooltipObject.SetActive(hasTooltip);
            if (tooltipHaver && tooltipHaver.enabled)
            {
                tooltipTitle.text = tooltipHaver.GetTitle();
                tooltipDescription.text = tooltipHaver.GetDescription();
            }
        }

        private void LerpPointer()
        {
            if (!targetSelectable) return;
            
            targetLerpState.position = GetSelectablePosition(targetSelectable);
            targetLerpState.size = GetSelectableSize(targetSelectable);
            
            lerpVal = Mathf.Lerp(lerpVal, 1.0f, Time.deltaTime * lerpSpeed);
            LerpState currentLerpState = GetCurrentLerpState();
            rectTransform.position = currentLerpState.position;
            rectTransform.sizeDelta = currentLerpState.size;
        }

        private LerpState GetCurrentLerpState()
        {
            LerpState currentLerpState = new()
            {
                position = Vector2.Lerp(oldLerpState.position, targetLerpState.position, lerpVal),
                size = Vector2.Lerp(oldLerpState.size, targetLerpState.size, lerpVal)
            };
            return currentLerpState;
        }

        private Vector2 GetSelectablePosition(Selectable a) => a.GetComponent<RectTransform>().GetWorldRect().center;    
        private Vector2 GetSelectableSize(Selectable a) => a.GetComponent<RectTransform>().rect.size + new Vector2(paddingX, paddingY);
        
        public void SetColor(Color newColor) => crosshairImage.color = newColor;
    }
}