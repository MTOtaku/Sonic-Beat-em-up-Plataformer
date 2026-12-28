using UnityEngine;
using Core.FSM;

namespace Characters.Player {
    public class PlayerAirState : IState {
        private readonly PlayerController player;
        private bool isFalling;

        public PlayerAirState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            isFalling = player.Movement.VerticalVelocity <= 0;
            player.CharacterAnimator.Play(isFalling ? player.Animations.Fall : player.Animations.Jump);
        }

        public void Tick(){
            if (!player.Reader.JumpHeld)
                player.Movement.CutJump();
            
            if (player.Movement.HasLanded) {
                player.ReturnToNeutral();
                return;
            }

            if (player.TryStartAirAction()) {
                return;
            }
            
            if (player.TryCoyoteJump()) {
                isFalling = false;
                player.CharacterAnimator.Play(player.Animations.Jump);
                return;
            }

            if (player.TryAirJump()) {
                isFalling = false;
                player.CharacterAnimator.Play(player.Animations.AirJump);
                return;
            }

            if (player.TryStartFlight()) {
                return;
            }

            if (player.Movement.VerticalVelocity < 0 && player.Movement.HitWall && player.IsPushingWall) {
                player.StateMachine.ChangeState(player.WallSlideState);
                return;
            }

            Vector2 input = player.Reader.MoveInput;
            player.Movement.Move(input);
            player.UpdateFacing(input);

            bool fallingNow = player.Movement.VerticalVelocity <= 0;

            if (fallingNow && !isFalling) {
                isFalling = true;
                player.CharacterAnimator.Play(player.Animations.Fall);
            }
        }

        public void Exit(){
        }
    }
}