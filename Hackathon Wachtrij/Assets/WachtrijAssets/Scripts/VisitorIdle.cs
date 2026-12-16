using UnityEngine;

namespace SwitchbackPark.QueueAssets
{
    [DisallowMultipleComponent]
    public sealed class VisitorIdle : MonoBehaviour
    {
        [SerializeField] private Transform body;
        [SerializeField] private Transform head;
        [SerializeField, Min(0)] private float phase;
        [SerializeField, Range(0, 0.08f)] private float weightShift = 0.027f;
        [SerializeField, Range(0, 35)] private float lookAngle = 17f;

        private Vector3 restPosition;
        private Quaternion restBody;
        private Quaternion restHead;

        private void Awake()
        {
            if (body != null)
            {
                restPosition = body.localPosition;
                restBody = body.localRotation;
            }
            if (head != null)
                restHead = head.localRotation;
        }

        private void Update()
        {
            float time = Time.time + phase;
            if (body != null)
            {
                float sway = Mathf.Sin(time * 1.24f);
                body.localPosition = restPosition + new Vector3(sway * weightShift, 0f, 0f);
                body.localRotation = restBody * Quaternion.Euler(0f, sway * 3f, -sway * 1.7f);
            }

            if (head != null)
            {
                float glance = Mathf.SmoothStep(-1f, 1f, 0.5f + 0.5f * Mathf.Sin(time * 0.72f));
                head.localRotation = restHead * Quaternion.Euler(Mathf.Sin(time * 0.83f) * 4f, glance * lookAngle, 0f);
            }
        }

        private void OnDisable()
        {
            if (!Application.isPlaying)
                return;
            if (body != null)
            {
                body.localPosition = restPosition;
                body.localRotation = restBody;
            }
            if (head != null)
                head.localRotation = restHead;
        }
    }
}
