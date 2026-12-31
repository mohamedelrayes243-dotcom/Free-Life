using UnityEngine;

namespace FreeLife.Player
{
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private float distance = 5.2f;
        [SerializeField] private float height = 2.1f;
        [SerializeField] private float followSharpness = 10f;

        private Transform target;
        private bool vehicleMode;
        private float yawOffset;

        public void SetTarget(Transform newTarget, bool driving)
        {
            target = newTarget;
            vehicleMode = driving;
        }

        private void LateUpdate()
        {
            if (target == null)
                return;

            if (Input.GetMouseButton(1))
                yawOffset += Input.GetAxis("Mouse X") * 3f;

            float yaw = target.eulerAngles.y + yawOffset;
            Quaternion rotation = Quaternion.Euler(12f, yaw, 0f);
            float currentDistance = vehicleMode ? distance + 1f : distance;
            Vector3 focus = target.position + Vector3.up * (vehicleMode ? 1.25f : height);
            Vector3 desiredPosition = focus - rotation * Vector3.forward * currentDistance;
            transform.position = Vector3.Lerp(transform.position, desiredPosition, followSharpness * Time.deltaTime);
            transform.rotation = Quaternion.LookRotation(focus - transform.position, Vector3.up);
        }
    }
}
