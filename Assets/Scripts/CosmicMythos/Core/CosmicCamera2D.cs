using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Top-down 2D camera controller with smooth player + aim-lead tracking,
    /// room-transition snapping, and combat screen shake.
    /// </summary>
    public class CosmicCamera2D : MonoBehaviour
    {
        public static CosmicCamera2D Instance { get; private set; }

        [Header("Follow Target")]
        public Transform target;
        public SiblingController2D siblingController;
        public float followSmoothSpeed = 12f;
        public float aimLeadDistance = 0.8f;
        public float zOffset = -10f;

        [Header("Isaac Room-Lock Camera")]
        public bool roomLockMode = true;
        public Vector2 roomCenter;
        [Range(0f, 1f)] public float playerNudgeInsideRoom = 0.12f;

        private float _shakeTimer;
        private float _shakeDuration;
        private float _shakeIntensity;
        private Vector3 _basePosition;

        private void Awake()
        {
            Instance = this;
            _basePosition = transform.position;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector2 desiredXY;
            if (roomLockMode)
            {
                // Isaac-style room framing: stay centered on active room with subtle player nudge
                Vector2 offsetFromRoom = (Vector2)target.position - roomCenter;
                desiredXY = roomCenter + (offsetFromRoom * playerNudgeInsideRoom);
            }
            else
            {
                desiredXY = (Vector2)target.position;
                if (siblingController != null)
                {
                    desiredXY += siblingController.AimDirection * aimLeadDistance;
                }
            }

            Vector3 targetPos = new Vector3(desiredXY.x, desiredXY.y, zOffset);
            _basePosition = Vector3.Lerp(_basePosition, targetPos, Time.unscaledDeltaTime * followSmoothSpeed);

            Vector3 shakeOffset = Vector3.zero;
            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.unscaledDeltaTime;
                float t = _shakeDuration > 0f ? Mathf.Clamp01(_shakeTimer / _shakeDuration) : 0f;
                Vector2 offset2D = Random.insideUnitCircle * (_shakeIntensity * t);
                shakeOffset = new Vector3(offset2D.x, offset2D.y, 0f);
            }

            transform.position = _basePosition + shakeOffset;
        }

        public void SetRoomFocus(Vector2 center)
        {
            roomCenter = center;
        }

        public void SnapToTarget()
        {
            if (target == null) return;
            _basePosition = new Vector3(target.position.x, target.position.y, zOffset);
            transform.position = _basePosition;
        }

        public void Shake(float intensity = 0.2f, float duration = 0.14f)
        {
            _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
            _shakeDuration = Mathf.Max(_shakeDuration, duration);
            _shakeTimer = Mathf.Max(_shakeTimer, duration);
        }
    }
}
