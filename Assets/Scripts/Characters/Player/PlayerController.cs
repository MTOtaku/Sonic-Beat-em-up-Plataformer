using UnityEngine;
using Characters.Shared;
using Core.FSM;

namespace Characters.Player {
    [RequireComponent(typeof(CharacterMovement))]
    [RequireComponent(typeof(PlayerInputReader))]
    [RequireComponent(typeof(CharacterVisual))]
    public class PlayerController : MonoBehaviour {
        public CharacterMovement Movement;
        public PlayerInputReader Reader;
        public CharacterVisual Visual;
        
        public StateMachine StateMachine { get; private set; }
        public PlayerIdleState IdleState { get; private set; }
        public PlayerWalkState WalkState { get; private set; }
        
        private void Awake(){
            Movement = GetComponent<CharacterMovement>();
            Reader = GetComponent<PlayerInputReader>();
            Visual = GetComponent<CharacterVisual>();
            
            StateMachine = new StateMachine();
            IdleState = new PlayerIdleState(this);
            WalkState = new PlayerWalkState(this);
        }

        public void Start(){
            StateMachine.ChangeState(IdleState);
        }
        
        private void Update(){
            Reader.ReadInput();
            StateMachine.Tick();
        }
    }
}