using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerBlockState : IState {
        private readonly PlayerController player;
        private bool isOnGround;
        
        public PlayerBlockState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            player.Movement.Stop();
            player.Guard.StartGuard();

            isOnGround = player.Movement.IsGrounded;
            player.CharacterAnimator.Play(isOnGround ? player.Animations.GroundBlockHold : player.Animations.AirBlockHold);
        }

        public void Tick(){
            if (!player.Reader.BlockHeld) {
                player.StateMachine.ChangeState(player.Reader.MoveInput != Vector2.zero ? player.WalkState : player.IdleState);
                return;
            }

            if (player.Movement.IsGrounded && !isOnGround) {
                isOnGround = true;
                player.CharacterAnimator.Play(player.Animations.GroundBlockHold);
            }
        }

        public void Exit(){
            player.Guard.StopGuard();
        }

        public void OnBlocked(HitData hit){
            Vector3 push = hit.Knockback;
            push.y = 0f;

            player.Movement.ApplyImpulse(push * player.Guard.BlockPushMultiplier);
            player.CharacterAnimator.Play(isOnGround ? player.Animations.GroundBlockHit : player.Animations.AirBlockHit);
        }
    }
}