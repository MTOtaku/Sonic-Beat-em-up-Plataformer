using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Characters.Player {
    public class PlayerInputReader : MonoBehaviour {

        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference jumpAction;
        [SerializeField] private InputActionReference attackAction;
        [SerializeField] private InputActionReference specialAction;
        [SerializeField] private InputActionReference ultimateAction;
        [SerializeField] private InputActionReference blockAction;
        [SerializeField] private InputActionReference grabAction;
        [SerializeField] private InputActionReference lockOnAction;
        [SerializeField] private InputActionReference nextTargetAction;

        public Vector2 MoveInput { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool AttackPressed  { get; private set; }
        public bool BlockPressed { get; private set; }
        public bool BlockHeld { get; private set; }
        public bool lockOnPressed { get; private set; }
        public bool nextTargetPressed { get; private set; }

        private void OnEnable(){
            moveAction.action.Enable();
            jumpAction.action.Enable();
            attackAction.action.Enable();
            blockAction.action.Enable();
        }

        private void OnDisable(){
            moveAction.action.Disable();
            jumpAction.action.Disable();
            attackAction.action.Disable();
            blockAction.action.Disable();
        }

        public void ReadInput(){
            MoveInput = moveAction.action.ReadValue<Vector2>();
            JumpPressed = jumpAction.action.WasPressedThisFrame();
            AttackPressed = attackAction.action.WasPressedThisFrame();
            BlockPressed = blockAction.action.WasPressedThisFrame();
            BlockHeld = blockAction.action.IsPressed();
            lockOnPressed = lockOnAction.action.WasPressedThisFrame();
            nextTargetPressed = nextTargetAction.action.WasPressedThisFrame();
        }
    }
}