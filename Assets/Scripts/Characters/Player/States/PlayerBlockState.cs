using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerBlockState : IState {
        private readonly PlayerController player;

        public PlayerBlockState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            player.Movement.Stop();
            player.Guard.StartGuard();
            player.CharacterAnimator.Play("GroundBlockHold");
        }

        public void Tick(){
            if (!player.Reader.BlockHeld) {
                player.StateMachine.ChangeState(player.Reader.MoveInput != Vector2.zero ? player.WalkState : player.IdleState);
            }
        }

        public void Exit(){
            player.Guard.StopGuard();
        }

        public void OnBlocked(HitData hit){
            Vector3 push = hit.Knockback;
            push.y = 0f;

            player.Movement.ApplyImpulse(push * player.Guard.BlockPushMultiplier);
            player.CharacterAnimator.Play("GroundBlockHit");
        }
    }
}