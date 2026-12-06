using UnityEngine;

namespace Characters.Shared {
    [RequireComponent(typeof(CharacterController))]
    public class CharacterMovement : MonoBehaviour {

        [Header("Basic Settings")] 
        [SerializeField] private float moveSpeed = 10.0f;
        [SerializeField] private float jumpHeight = 1.0f;
        [SerializeField] private float gravity = 30f;
        
        public bool IsGrounded { get; private set; }
        public float VerticalVelocity => verticalVelocity;
        
        private CharacterController controller;
        
        private Vector2 moveInput;
        private float verticalVelocity;

        private void Awake(){
            controller = GetComponent<CharacterController>();
        }


        public void Move(Vector2 input){
            moveInput = input;
        }

        public void Jump(){
            if (IsGrounded) {
                verticalVelocity =
                    Mathf.Sqrt(2f * gravity * jumpHeight);
            }
        }

        public void Stop(){
            moveInput = Vector2.zero;
        }

        void Update(){
            IsGrounded = controller.isGrounded;

            if (IsGrounded && verticalVelocity < 0f) {
                verticalVelocity = -2f;
            }

            Vector3 horizontal = new Vector3(moveInput.x, 0f, moveInput.y);
            if (horizontal.sqrMagnitude > 1f) {
                horizontal.Normalize();
            }

            verticalVelocity -= gravity * Time.deltaTime;
            Vector3 finalMove = (horizontal * moveSpeed) + (Vector3.up * verticalVelocity);
            controller.Move(finalMove * Time.deltaTime);
        }
    }
}