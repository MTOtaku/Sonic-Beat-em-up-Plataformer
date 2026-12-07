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
        
        public StateMachine StateMachine { get; private set; }
        public PlayerIdleState IdleState { get; private set; }
        public PlayerWalkState WalkState { get; private set; }
        public PlayerAirState AirState { get; private set; }
        public PlayerAttackState AttackState { get; private set; }
        
        [SerializeField] private ComboAction[] groundCombo;
        
        public ComboAction[] GroundCombo => groundCombo;
        
        private void Awake(){
            Movement = GetComponent<CharacterMovement>();
            Reader = GetComponent<PlayerInputReader>();
            Visual = GetComponent<CharacterVisual>();
            Hitbox = GetComponentInChildren<Hitbox>();
            CharacterAnimator = GetComponent<CharacterAnimator>();
            
            StateMachine = new StateMachine();
            IdleState = new PlayerIdleState(this);
            WalkState = new PlayerWalkState(this);
            AirState = new PlayerAirState(this);
            AttackState = new PlayerAttackState(this);
        }

        private void Start(){
            StateMachine.ChangeState(IdleState);
        }
        
        private void Update(){
            Reader.ReadInput();
            StateMachine.Tick();
        }
    }
}