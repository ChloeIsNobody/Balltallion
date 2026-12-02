using System.Collections;
using NaughtyAttributes;
using UnityEngine;

namespace Balltallion.UI.Components
{
    public class SimpleWaveAnimator : MonoBehaviour
    {
        [SerializeField] private float frequency = 1.0f;
        [SerializeField] private bool positionBasedOffset;
        [SerializeField, HideIf("HasPositionBasedOffset")] private float timeOffset = 0.0f;
        [SerializeField, ShowIf("HasPositionBasedOffset")] private float xOffsetFactor;
        [SerializeField, ShowIf("HasPositionBasedOffset")] private float yOffsetFactor;

        [Header("Position")]
        [SerializeField] private Vector3 positionOffset;
        [SerializeField] private float positionTimeOffset;
        
        [Header("Rotation")]
        [SerializeField] private float rotationOffset;
        [SerializeField] private float rotationTimeOffset;
        
        [Header("Scale")]
        [SerializeField] private Vector3 scaleOffset;
        [SerializeField] private float scaleTimeOffset;

        private Vector3 originalPosition;
        private float originalRotation;
        private Vector3 originalScale;

        private float timeOffsetReal;

        private void Awake()
        {
            originalPosition = transform.localPosition;
            originalRotation = transform.localEulerAngles.z;
            originalScale = transform.localScale;
        }

        private void Start()
        {
            StartCoroutine(DelayedStart());
        }

        private IEnumerator DelayedStart()
        {
            yield return null;
            if (positionBasedOffset)
            {
                if (xOffsetFactor == 0.0f && yOffsetFactor == 0.0f) Debug.LogWarning("Wave Animator: xOffsetFactor and yOffsetFactor cannot both be 0.0f");
                timeOffsetReal = transform.position.x / xOffsetFactor + transform.position.y / yOffsetFactor;
            }
            else
            {
                timeOffsetReal = timeOffset;
            }
        }

        private void Update()
        {
            transform.localPosition = originalPosition + positionOffset * Mathf.Sin(Mathf.Deg2Rad * 360.0f * (frequency * Time.unscaledTime + timeOffsetReal + positionTimeOffset));
            float rotation = originalRotation + rotationOffset * Mathf.Sin(Mathf.Deg2Rad * 360.0f * (frequency * Time.unscaledTime + timeOffsetReal + rotationTimeOffset));
            transform.localRotation = Quaternion.Euler(0.0f, 0.0f, rotation);
            transform.localScale = originalScale + scaleOffset * Mathf.Sin(Mathf.Deg2Rad * 360.0f * (frequency * Time.unscaledTime + timeOffsetReal + scaleTimeOffset));
        }
        
        private bool HasPositionBasedOffset() => positionBasedOffset;
    }
}
