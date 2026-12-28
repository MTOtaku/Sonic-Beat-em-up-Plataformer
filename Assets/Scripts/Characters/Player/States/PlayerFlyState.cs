using Characters.Shared;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerFlyState : IState {
        private readonly PlayerController player;
        private float lastJumpTime;

        public PlayerFlyState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            lastJumpTime = -1f;

            player.Movement.StopVertical();
            player.Movement.SetGravityScale(0f);
            player.CharacterAnimator.Play(player.Animations.Fly);
        }

        public void Tick(){
            if (player.Movement.HasLanded) {
                player.ReturnToNeutral();
                return;
            }

            if (player.TryStartAirAction()) {
                return;
            }

            bool shouldStop = IsDoubleTap()
                              || player.AirActions.ConsumeFlightTime(Time.deltaTime)
                              || player.FormHandler.IsRevertPending;

            if (shouldStop) {
                player.StateMachine.ChangeState(player.AirState);
                return;
            }

            MovementStats stats = player.Movement.Stats;
            float vertical = player.Reader.JumpHeld ? stats.FlyRiseSpeed : -stats.FlyFallSpeed;
            player.Movement.SetVerticalVelocity(vertical);

            Vector2 input = player.Reader.MoveInput;
            player.Movement.Move(input);
            player.UpdateFacing(input);
        }

        public void Exit(){
            player.Movement.SetGravityScale(1f);
        }

        private bool IsDoubleTap(){
            if (!player.Reader.JumpPressed) {
                return false;
            }

            player.Reader.ConsumeJumpBuffer();

            bool isDoubleTap = Time.time - lastJumpTime <= player.Movement.Stats.DoubleTapWindow;
            lastJumpTime = Time.time;
            return isDoubleTap;
        }
    }
}