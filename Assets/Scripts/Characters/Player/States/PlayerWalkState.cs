using UnityEngine;
using Core.FSM;

namespace Characters.Player {
    public class PlayerWalkState : IState {
        private readonly PlayerController player;
        
        public PlayerWalkState(PlayerController player){
            this.player = player;
        }

        public void Enter(){ }

        public void Tick(){
            Vector2 input = player.Reader.MoveInput;
            
            if (input == Vector2.zero) {
                player.StateMachine.ChangeState(player.IdleState);
                return;
            }
            player.Movement.Move(input);
            player.Visual.FaceDirection(input.x);
        }
        
        public void Exit(){}
    }
}