using UnityEngine;
using UnityEngine.EventSystems;

namespace Characters.Shared {
    [RequireComponent(typeof(CharacterController))]
    public class CharacterMovement : MonoBehaviour {

        [Header("Basic Settings")] [SerializeField]
        private float moveSpeed = 10.0f;

        [SerializeField] private float jumpHeight = 1.0f;
        [SerializeField] private float gravity = 30f;

        public bool IsGrounded { get; private set; }

        private CharacterController controller;

        // As 2 seguintes linhas eu não sei se são necessarias mesmo
        private Vector3 moveDirection; // Posso usar o Vector3 Direto ou teria que pegar o Vector2 e converter pro 3?
        private float verticalVelocity;

        private void Awake(){
            controller = GetComponent<CharacterController>();
        }


        public void Move(Vector3 direction){
            direction.y = 0f; // Pelo visto isso garante que não se mova no Y sem ser pulo
            new Vector3(moveDirection.x, 0f, moveDirection.y);
        }

        public void Jump(){
            if (IsGrounded) {
                verticalVelocity =
                    Mathf.Sqrt(2f * gravity *
                               jumpHeight); // Provavelmente posso fazer de outra forma se for melhor, também mudar para double jump que com certeza terá
            }
        }

        public void Stop(){
            moveDirection = Vector3.zero;
        }

        void Update(){
            IsGrounded = controller.isGrounded;

            if (IsGrounded && verticalVelocity < 0f) {
                verticalVelocity = -2f; // Não sei o porque disso, quero entender se pode remover ou tem que mudar isso
            }

            Vector3 horizontal = new Vector3(moveDirection.x, 0f, moveDirection.y);
            if (horizontal.sqrMagnitude > 1f) { // Preciso entender o que é este sqrMagnitude
                horizontal.Normalize();
            }

            verticalVelocity -= gravity * Time.deltaTime;
            Vector3 finalMove = (horizontal * moveSpeed) + (Vector3.up * verticalVelocity);
            controller.Move(finalMove * Time.deltaTime);
        }
    }
}