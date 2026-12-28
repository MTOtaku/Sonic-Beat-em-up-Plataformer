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
            player.Movement.Move(Vector2.zero); // para deslizando, pela Deceleration (o Stop() pararia na hora)

            wasLocked = player.LockOn.IsLocked;
            player.CharacterAnimator.Play(wasLocked ? player.Animations.IdleLockOn : player.Animations.Idle);
        }

        public void Tick(){
            if (!player.Movement.IsGrounded) {
                player.StateMachine.ChangeState(player.AirState);
                return;
            }

            if (player.TryStartGroundAction()) {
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