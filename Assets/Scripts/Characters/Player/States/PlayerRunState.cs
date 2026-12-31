using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerRunState : IState {
        private readonly PlayerController player;
        private float direction;
        private bool isBraking;

        public PlayerRunState(PlayerController player){
            this.player = player;
        }

        public void SetDirection(float runDirection){
            direction = Mathf.Sign(runDirection);
        }

        public void Enter(){
            isBraking = false;

            player.Movement.SetRunning(true);
            player.Visual.FaceDirection(direction);
            player.CharacterAnimator.Play(player.Animations.Run);
        }

        public void Tick(){
            if (!player.Movement.IsGrounded) {
                player.StateMachine.ChangeState(player.AirState);
                return;
            }
            
            bool isFastEnough = player.Movement.HorizontalSpeed >= player.Movement.Stats.DashAttackMinSpeed;
            if (!isBraking && isFastEnough && player.Reader.AttackPressed && player.MoveSet.DashAttack != null) {
                player.StateMachine.ChangeState(player.DashAttackState);
                return;
            }
            
            if (player.TryStartGroundAction()) {
                return;
            }

            if (isBraking) {
                TickBrake();
                return;
            }

            Vector2 input = player.Reader.MoveInput;

            if (input.x * direction < 0.5f) {
                StartBrake();
                return;
            }

            player.Movement.Move(input);
        }

        public void Exit(){
            bool leavingGround = player.Movement.VerticalVelocity > 0f || !player.Movement.IsGrounded;

            if (leavingGround && !isBraking)
                player.Movement.KeepRunMomentum();

            player.Movement.SetRunning(false);
        }

        private void StartBrake(){
            isBraking = true;
            player.Movement.Move(Vector2.zero);
            player.CharacterAnimator.Play(player.Animations.RunBrake);
        }

        private void TickBrake(){
            if (player.Movement.HorizontalSpeed > 0.1f) {
                return;
            }

            player.ReturnToNeutral();
        }
    }
}