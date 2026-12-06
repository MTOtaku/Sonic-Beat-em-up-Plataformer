using UnityEngine;
using Core.FSM;

namespace Characters.Player {
    public class PlayerIdleState : IState {
        private readonly PlayerController player;

        public PlayerIdleState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            player.Movement.Stop();
        }

        public void Tick(){
            if (player.Reader.MoveInput != Vector2.zero) {
                player.StateMachine.ChangeState(player.WalkState);
            }
        }
        
        public void Exit(){}
    }
}