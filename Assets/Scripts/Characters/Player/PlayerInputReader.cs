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
        [SerializeField] private float doubleTapWindow = 0.25f;

        public Vector2 DoubleTapDirection { get; private set; }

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

        private Vector2 lastTapDirection;
        private float lastTapTime = float.NegativeInfinity;
        private bool wasNeutral = true;
        private float lastJumpPressTime = float.NegativeInfinity;
        private bool pendingJump;
        private bool pendingAttack;
        private bool pendingBlock;
        private bool pendingSpecial;
        private bool pendingUltimate;
        private Vector2 pendingDoubleTap;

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

        public void ReadInput(bool isFrozen = false){
            MoveInput = moveAction.action.ReadValue<Vector2>();
            JumpHeld = jumpAction.action.IsPressed();
            BlockHeld = blockAction.action.IsPressed();
            SpecialHeld = specialAction.action.IsPressed();

            JumpPressed = ReadPress(jumpAction, ref pendingJump, isFrozen);
            AttackPressed = ReadPress(attackAction, ref pendingAttack, isFrozen);
            BlockPressed = ReadPress(blockAction, ref pendingBlock, isFrozen);
            SpecialPressed = ReadPress(specialAction, ref pendingSpecial, isFrozen);
            UltimatePressed = ReadPress(ultimateAction, ref pendingUltimate, isFrozen);

            LockOnPressed = lockOnAction.action.WasPressedThisFrame();
            NextTargetPressed = nextTargetAction.action.WasPressedThisFrame();

            if (JumpPressed) {
                lastJumpPressTime = Time.time;
            }

            Vector2 tap = ReadDoubleTap();

            if (tap == Vector2.zero) {
                tap = pendingDoubleTap;
            }

            pendingDoubleTap = isFrozen ? tap : Vector2.zero;
            DoubleTapDirection = isFrozen ? Vector2.zero : tap;
        }

        // Garante o Input Buffer mesmo com o congelamento do HitStop
        private static bool ReadPress(InputActionReference input, ref bool pending, bool isFrozen){
            bool pressed = input.action.WasPressedThisFrame() || pending;
            pending = isFrozen && pressed;
            return !isFrozen && pressed;
        }

        public void ConsumeJumpBuffer(){
            lastJumpPressTime = float.NegativeInfinity;
        }

        private Vector2 ReadDoubleTap(){
            bool isNeutral = MoveInput.sqrMagnitude < 0.25f;

            if (isNeutral) {
                wasNeutral = true;
                return Vector2.zero;
            }

            if (!wasNeutral) {
                return Vector2.zero;
            }

            wasNeutral = false;
            Vector2 direction = ToCardinal(MoveInput);

            if (direction == lastTapDirection && Time.time - lastTapTime <= doubleTapWindow) {
                lastTapTime = float.NegativeInfinity;
                return direction;
            }

            lastTapDirection = direction;
            lastTapTime = Time.time;
            return Vector2.zero;
        }

        private static Vector2 ToCardinal(Vector2 input){
            return Mathf.Abs(input.x) >= Mathf.Abs(input.y)
                ? new Vector2(Mathf.Sign(input.x), 0f)
                : new Vector2(0f, Mathf.Sign(input.y));
        }
    }
}