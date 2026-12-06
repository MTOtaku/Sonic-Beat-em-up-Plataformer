using UnityEngine;
using Core.FSM;

namespace Characters.Player {
    public class PlayerAirState : IState {
        private readonly PlayerController player;

        public PlayerAirState(PlayerController player){
            this.player = player;
        }

        public void Enter(){ }

        public void Tick(){
            if (player.Movement.IsGrounded && player.Movement.VerticalVelocity <= 0) {
                if (player.Reader.MoveInput != Vector2.zero) {
                    player.StateMachine.ChangeState(player.WalkState);
                }
                else {
                    player.StateMachine.ChangeState(player.IdleState);
                }
                return; // Esta linha pelo proprio rider mostra cinza, pois não está fazendo nada, então pelo visto não preciso de return neste?
            }
        }
        
        public void Exit(){}
    }
}