using UnityEngine;
using FreeLife.Player;
using FreeLife.UI;

namespace FreeLife.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleController : MonoBehaviour
    {
        [SerializeField] private WheelCollider[] wheels = new WheelCollider[4];
        [SerializeField] private Transform[] wheelMeshes = new Transform[4];
        [SerializeField] private float motorTorque = 1250f;
        [SerializeField] private float brakeTorque = 2400f;
        [SerializeField] private float maxSteerAngle = 28f;

        private Rigidbody body;
        private PlayerController driver;
        private bool occupied;

        public bool IsOccupied => occupied;

        public void Configure(WheelCollider[] wheelColliders, Transform[] meshes)
        {
            wheels = wheelColliders;
            wheelMeshes = meshes;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.mass = 1150f;
            body.centerOfMass = new Vector3(0f, -0.35f, 0f);
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }

        private void Update()
        {
            if (!occupied)
                return;

            if (Input.GetKeyDown(KeyCode.E))
                ExitVehicle();

            SyncWheelMeshes();
        }

        private void FixedUpdate()
        {
            if (!occupied)
                return;

            Vector2 input = MobileHud.MoveInput;
            float steer = Mathf.Clamp(input.x + Input.GetAxisRaw("Horizontal"), -1f, 1f);
            float throttle = Mathf.Clamp(input.y + Input.GetAxisRaw("Vertical"), -1f, 1f);
            bool braking = Input.GetKey(KeyCode.Space) || MobileHud.BrakeHeld;

            for (int i = 0; i < wheels.Length; i++)
            {
                WheelCollider wheel = wheels[i];
                if (wheel == null)
                    continue;

                wheel.steerAngle = i < 2 ? steer * maxSteerAngle : 0f;
                wheel.motorTorque = i >= 2 ? throttle * motorTorque : 0f;
                wheel.brakeTorque = braking ? brakeTorque : 0f;
            }
        }

        public bool TryEnter(PlayerController player)
        {
            if (occupied || player == null || Vector3.Distance(player.transform.position, transform.position) > 3.2f)
                return false;

            driver = player;
            occupied = true;
            driver.SetDriving(true);
            driver.transform.position = transform.position;
            ThirdPersonCamera cameraRig = Camera.main != null ? Camera.main.GetComponent<ThirdPersonCamera>() : null;
            if (cameraRig != null)
                cameraRig.SetTarget(transform, true);
            return true;
        }

        public void ExitVehicle()
        {
            if (!occupied || driver == null)
                return;

            Vector3 exitPosition = transform.position + transform.right * 2f + Vector3.up * 0.15f;
            driver.transform.position = exitPosition;
            driver.SetDriving(false);
            occupied = false;

            ThirdPersonCamera cameraRig = Camera.main != null ? Camera.main.GetComponent<ThirdPersonCamera>() : null;
            if (cameraRig != null)
                cameraRig.SetTarget(driver.transform, false);
            driver = null;
        }

        private void SyncWheelMeshes()
        {
            int count = Mathf.Min(wheels.Length, wheelMeshes.Length);
            for (int i = 0; i < count; i++)
            {
                if (wheels[i] == null || wheelMeshes[i] == null)
                    continue;
                wheels[i].GetWorldPose(out Vector3 position, out Quaternion rotation);
                wheelMeshes[i].SetPositionAndRotation(position, rotation);
            }
        }
    }
}
