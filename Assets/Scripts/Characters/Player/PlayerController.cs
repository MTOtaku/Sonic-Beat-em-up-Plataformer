using UnityEngine;
using Characters.Shared;
using Core.FSM;

namespace Characters.Player {
    [RequireComponent(typeof(CharacterMovement))]
    [RequireComponent(typeof(PlayerInputReader))]
    [RequireComponent(typeof(CharacterVisual))]
    public class PlayerController : MonoBehaviour {
        public CharacterMovement Movement { get; private set; }
        public PlayerInputReader Reader { get; private set; }
        public CharacterVisual Visual { get; private set; }
        
        public StateMachine StateMachine { get; private set; }
        public PlayerIdleState IdleState { get; private set; }
        public PlayerWalkState WalkState { get; private set; }
        public PlayerAirState AirState { get; private set; }
        
        private void Awake(){
            Movement = GetComponent<CharacterMovement>();
            Reader = GetComponent<PlayerInputReader>();
            Visual = GetComponent<CharacterVisual>();
            
            StateMachine = new StateMachine();
            IdleState = new PlayerIdleState(this);
            WalkState = new PlayerWalkState(this);
            AirState = new PlayerAirState(this);
        }

        private void Start(){
            StateMachine.ChangeState(IdleState);
        }
        
        private void Update(){
            Reader.ReadInput();
            StateMachine.Tick();
            Debug.Log(StateMachine.CurrentState);
        }
    }
}