using UnityEngine;
using Core.FSM;

namespace Characters.Player {
    public class PlayerIdleState : IState {
        private readonly PlayerController player;
        private bool IsLocked => player.LockOn.IsLocked;
        public PlayerIdleState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            player.Movement.Stop();
            player.CharacterAnimator.Play(IsLocked ? "Idle_lockon" : "Idle");
        }

        public void Tick(){
            if (!player.Movement.IsGrounded) {
                player.StateMachine.ChangeState(player.AirState);
                return;
            }
            
            if (player.Reader.BlockPressed) {
                player.StateMachine.ChangeState(player.BlockState);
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
            }
        }
        
        public void Exit(){}
    }
}