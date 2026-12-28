using UnityEngine;
using Core.FSM;

namespace Characters.Player {
    public class PlayerWallSlideState : IState {
        private readonly PlayerController player;

        public PlayerWallSlideState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            player.Movement.SetWallSliding(true);
            player.Visual.FaceDirection(-player.Movement.WallNormal.x);
            player.CharacterAnimator.Play(player.Animations.WallSlide);
        }

        public void Tick(){
            if (player.Movement.IsGrounded) {
                player.StateMachine.ChangeState(player.IdleState);
                return;
            }
            
            if (player.Reader.JumpPressed) {
                player.Reader.ConsumeJumpBuffer();
                player.StateMachine.ChangeState(player.WallJumpState);
                return;
            }

            if (!player.Movement.HitWall || !player.IsPushingWall) {
                player.StateMachine.ChangeState(player.AirState);
                return;
            }

            Vector3 intoWall = -player.Movement.WallNormal;
            player.Movement.Move(new Vector2(intoWall.x, intoWall.z));
        }

        public void Exit(){
            player.Movement.SetWallSliding(false);
        }
    }
}