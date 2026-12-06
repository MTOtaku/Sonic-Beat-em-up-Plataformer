using UnityEngine;
using UnityEngine.InputSystem;

namespace Characters.Player {
    public class PlayerInputReader : MonoBehaviour {

        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference jumpAction;

        public Vector2 MoveInput { get; private set; }
        public bool JumpPressed { get; private set; }

        private void OnEnable(){
            moveAction.action.Enable();
            jumpAction.action.Enable();
        }

        private void OnDisable(){
            moveAction.action.Disable();
            jumpAction.action.Disable();
        }

        public void ReadInput(){
            MoveInput = moveAction.action.ReadValue<Vector2>();
            JumpPressed = jumpAction.action.WasPressedThisFrame();
        }
    }
}