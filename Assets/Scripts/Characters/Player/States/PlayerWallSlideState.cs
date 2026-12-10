using UnityEngine;
using Core.FSM;

namespace Characters.Player {
    public class PlayerWallSlideState : IState {
        private readonly PlayerController player;
        
        public PlayerWallSlideState(PlayerController player){
            this.player = player;
        }
        
        public void Enter(){
            player.StateMachine.ChangeState(player.WallSlideState);
            
        }

        public void Tick(){
            if (player.Movement.IsGrounded) {
                player.StateMachine.ChangeState(player.IdleState);
                return;
            }
            if (!player.Movement.HitWall || player.IsPushingWall) {
                player.StateMachine.ChangeState(player.AirState);
                return;
            }
            player.Movement.Move(player.Reader.MoveInput);
        }

        public void Exit(){
            // Não posso chamar player.isWallSliding pois é uma bool privada, e acho que não seria player.isPushingWall
            // Logo não tenho ideia de como eu desligo o wall slide ( a não ser que tenha faltado eu criar uma bool aqui que atualiza no controller ou CharacterMovement
        }
    }
}