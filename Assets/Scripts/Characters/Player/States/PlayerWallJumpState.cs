using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerWallJumpState : IState {
        private const float MoveLockDuration = 0.2f;
        private readonly PlayerController player;

        private float timer;

        public PlayerWallJumpState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            player.Movement.WallJump(player.Movement.WallNormal);
            player.Movement.Stop();
            player.Visual.FaceDirection(player.Movement.WallNormal.x);
            player.CharacterAnimator.Play(player.Animations.WallJump);
            timer = 0f;
            player.AirActions.Restore();
        }

        public void Tick(){
            timer += Time.deltaTime;
            if (timer >= MoveLockDuration) {
                player.StateMachine.ChangeState(player.AirState);
            }
        }

        public void Exit(){
        }
    }
}