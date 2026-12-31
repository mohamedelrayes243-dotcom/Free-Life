using UnityEngine;
using FreeLife.UI;

namespace FreeLife.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 4f;
        [SerializeField] private float runSpeed = 6f;
        [SerializeField] private float jumpHeight = 1.15f;
        [SerializeField] private float gravity = -22f;

        private CharacterController characterController;
        private Vector3 verticalVelocity;
        private Transform cameraTransform;
        private bool wantsJump;
        private bool wantsRun;
        private bool driving;

        public bool IsDriving => driving;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (driving)
                return;

            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;

            Vector2 input = MobileHud.MoveInput;
            input.x += Input.GetAxisRaw("Horizontal");
            input.y += Input.GetAxisRaw("Vertical");
            input = Vector2.ClampMagnitude(input, 1f);

            Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
            Vector3 right = cameraTransform != null ? cameraTransform.right : transform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 movement = forward * input.y + right * input.x;
            if (movement.sqrMagnitude > 1f)
                movement.Normalize();

            bool running = wantsRun || Input.GetKey(KeyCode.LeftShift);
            float speed = running ? runSpeed : walkSpeed;
            if (movement.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(movement), 12f * Time.deltaTime);

            if (characterController.isGrounded && verticalVelocity.y < 0f)
                verticalVelocity.y = -2f;

            if ((wantsJump || Input.GetKeyDown(KeyCode.Space)) && characterController.isGrounded)
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            wantsJump = false;
            verticalVelocity.y += gravity * Time.deltaTime;
            characterController.Move((movement * speed + verticalVelocity) * Time.deltaTime);
        }

        public void SetDriving(bool value)
        {
            driving = value;
            characterController.enabled = !value;
            foreach (Renderer renderer in GetComponentsInChildren<Renderer>())
                renderer.enabled = !value;
            verticalVelocity = Vector3.zero;
        }

        public void RequestJump() => wantsJump = true;
        public void SetRunning(bool value) => wantsRun = value;
    }
}
