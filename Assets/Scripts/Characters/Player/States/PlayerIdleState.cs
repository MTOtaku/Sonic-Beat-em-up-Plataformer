using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerIdleState : IState {
        private readonly PlayerController player;
        private bool wasLocked;

        public PlayerIdleState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            player.Movement.Stop();

            wasLocked = player.LockOn.IsLocked;
            player.CharacterAnimator.Play(wasLocked ? player.Animations.IdleLockOn : player.Animations.Idle);
        }

        public void Tick(){
            if (!player.Movement.IsGrounded) {
                player.StateMachine.ChangeState(player.AirState);
                return;
            }

            if (player.TryStartRevert()) {
                return;
            }

            if (player.Reader.BlockPressed) {
                player.StateMachine.ChangeState(player.BlockState);
                return;
            }

            if (player.TryStartUltimate()) {
                return;
            }

            if (player.Reader.SpecialPressed && player.TryStartSpecial()) {
                return;
            }

            if (player.Reader.AttackPressed) {
                player.StateMachine.ChangeState(player.AttackState);
                return;
            }

            if (player.Reader.JumpPressed) {
                player.Movement.Jump();
                player.StateMachine.ChangeState(player.AirState);
                return;
            }

            if (player.Reader.MoveInput != Vector2.zero) {
                player.StateMachine.ChangeState(player.WalkState);
                return;
            }

            bool isLocked = player.LockOn.IsLocked;

            if (isLocked != wasLocked) {
                wasLocked = isLocked;
                player.CharacterAnimator.Play(isLocked ? player.Animations.IdleLockOn : player.Animations.Idle);
            }

            player.UpdateFacing(Vector2.zero);
        }

        public void Exit(){
        }
    }
}