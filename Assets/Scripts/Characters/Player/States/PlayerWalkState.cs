using UnityEngine;
using Core.FSM;

namespace Characters.Player {
    public class PlayerWalkState : IState {
        private readonly PlayerController player;

        public PlayerWalkState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            player.CharacterAnimator.Play(player.Animations.Walk);
        }

        public void Tick(){
            if (!player.Movement.IsGrounded) {
                player.StateMachine.ChangeState(player.AirState);
                return;
            }
            
            if (player.TryStartGroundAction()) {
                return;
            }

            Vector2 input = player.Reader.MoveInput;

            if (input == Vector2.zero) {
                player.StateMachine.ChangeState(player.IdleState);
                return;
            }

            player.Movement.Move(input);
            player.UpdateFacing(input);
        }

        public void Exit(){
        }
    }
}