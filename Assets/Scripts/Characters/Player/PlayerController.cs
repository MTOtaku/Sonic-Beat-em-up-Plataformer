using UnityEngine;
using Characters.Shared;
using Combat;
using Core.FSM;

namespace Characters.Player {
    [RequireComponent(typeof(CharacterMovement))]
    [RequireComponent(typeof(PlayerInputReader))]
    [RequireComponent(typeof(CharacterVisual))]
    [RequireComponent(typeof(CharacterAnimator))]
    public class PlayerController : MonoBehaviour {
        public CharacterMovement Movement { get; private set; }
        public PlayerInputReader Reader { get; private set; }
        public CharacterVisual Visual { get; private set; }
        public Hitbox Hitbox { get; private set; }
        public CharacterAnimator CharacterAnimator { get; private set; }
        public GrabPoint GrabPoint { get; private set; }

        public StateMachine StateMachine { get; private set; }
        public PlayerIdleState IdleState { get; private set; }
        public PlayerWalkState WalkState { get; private set; }
        public PlayerAirState AirState { get; private set; }
        public PlayerAttackState AttackState { get; private set; }
        public PlayerAirAttackState AirAttackState { get; private set; }
        public PlayerWallSlideState WallSlideState { get; private set; }
        public PlayerWallJumpState WallJumpState { get; private set; }

        [SerializeField] private MoveSet moveSet;
        public MoveSet MoveSet => moveSet;

        public bool IsPushingWall {
            get {
                Vector2 input = Reader.MoveInput;
                Vector3 inputDirection = new Vector3(input.x, 0f, input.y);
                return Vector3.Dot(inputDirection, Movement.WallNormal) < -0.5f;
            }
        }

        public bool CanAirAttack { get; private set; } = true;

        private void Awake(){
            Movement = GetComponent<CharacterMovement>();
            Reader = GetComponent<PlayerInputReader>();
            Visual = GetComponent<CharacterVisual>();
            Hitbox = GetComponentInChildren<Hitbox>();
            CharacterAnimator = GetComponent<CharacterAnimator>();
            GrabPoint = GetComponentInChildren<GrabPoint>();

            StateMachine = new StateMachine();
            IdleState = new PlayerIdleState(this);
            WalkState = new PlayerWalkState(this);
            AirState = new PlayerAirState(this);
            AttackState = new PlayerAttackState(this);
            AirAttackState = new PlayerAirAttackState(this);
            WallSlideState = new PlayerWallSlideState(this);
            WallJumpState = new PlayerWallJumpState(this);
        }

        public void ConsumeAirAttack(){
            CanAirAttack = false;
        }

        public void RestoreAirAttack(){
            CanAirAttack = true;
        }

        private void Start(){
            StateMachine.ChangeState(IdleState);
        }

        private void Update(){
            Reader.ReadInput();
            
            if (Movement.IsGrounded) {
                RestoreAirAttack();
            }
            StateMachine.Tick();
        }
    }
}