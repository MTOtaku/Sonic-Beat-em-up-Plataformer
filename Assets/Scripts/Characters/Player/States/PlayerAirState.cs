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
            if (player.Movement.IsGrounded && player.Movement.VerticalVelocity <= 0) {
                if (player.Reader.MoveInput != Vector2.zero) {
                    player.StateMachine.ChangeState(player.WalkState);
                }
                else {
                    player.StateMachine.ChangeState(player.IdleState);
                }
                return;
            }
            
            if (player.TryStartUltimate()) {
                return;
            }
            
            if (player.Reader.SpecialPressed && player.TryStartSpecial()) {
                return;
            }
            
            if (player.Reader.AttackPressed && player.CanAirAttack && player.MoveSet.Air.Length > 0) {
                player.StateMachine.ChangeState(player.AirAttackState);
                return;
            }
            
            if (player.TryAirJump()) {
                isFalling = false;
                player.CharacterAnimator.Play(player.Animations.AirJump);
                return;
            }
            
            if (player.Movement.VerticalVelocity < 0 && player.Movement.HitWall && player.IsPushingWall) {
                player.StateMachine.ChangeState(player.WallSlideState);
                return;
            }

            if (player.Reader.BlockPressed) {
                if (player.MoveSet.CanAirDodge) {
                    if (player.HasAirDodge) {
                        player.StateMachine.ChangeState(player.AirDodgeState);
                    }
                    return;
                }

                player.StateMachine.ChangeState(player.BlockState);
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
        
        public void Exit(){}
    }
}