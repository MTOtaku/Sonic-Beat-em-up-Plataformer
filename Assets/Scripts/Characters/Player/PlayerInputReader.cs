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
        [SerializeField] private float jumpBufferTime = 0.12f;

        public Vector2 MoveInput { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool JumpHeld { get; private set; }
        public bool AttackPressed { get; private set; }
        public bool BlockPressed { get; private set; }
        public bool BlockHeld { get; private set; }
        public bool LockOnPressed { get; private set; }
        public bool NextTargetPressed { get; private set; }
        public bool SpecialPressed { get; private set; }
        public bool UltimatePressed { get; private set; }
        public bool SpecialHeld { get; private set; }
        public bool JumpBuffered => Time.time - lastJumpPressTime <= jumpBufferTime;

        private float lastJumpPressTime = float.NegativeInfinity;

        private void OnEnable(){
            moveAction.action.Enable();
            jumpAction.action.Enable();
            attackAction.action.Enable();
            blockAction.action.Enable();
            lockOnAction.action.Enable();
            nextTargetAction.action.Enable();
            specialAction.action.Enable();
            ultimateAction.action.Enable();
        }

        private void OnDisable(){
            moveAction.action.Disable();
            jumpAction.action.Disable();
            attackAction.action.Disable();
            blockAction.action.Disable();
            lockOnAction.action.Disable();
            nextTargetAction.action.Disable();
            specialAction.action.Disable();
            ultimateAction.action.Disable();
        }

        public void ReadInput(){
            MoveInput = moveAction.action.ReadValue<Vector2>();
            JumpPressed = jumpAction.action.WasPressedThisFrame();
            JumpHeld = jumpAction.action.IsPressed();
            AttackPressed = attackAction.action.WasPressedThisFrame();
            BlockPressed = blockAction.action.WasPressedThisFrame();
            BlockHeld = blockAction.action.IsPressed();
            LockOnPressed = lockOnAction.action.WasPressedThisFrame();
            NextTargetPressed = nextTargetAction.action.WasPressedThisFrame();
            SpecialPressed = specialAction.action.WasPressedThisFrame();
            UltimatePressed = ultimateAction.action.WasPressedThisFrame();
            SpecialHeld = specialAction.action.IsPressed();
            if (JumpPressed)
                lastJumpPressTime = Time.time;
        }

        public void ConsumeJumpBuffer(){
            lastJumpPressTime = float.NegativeInfinity;
        }
    }
}