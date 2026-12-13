using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerAirAttackState : IState {
        private readonly PlayerController player;
        private float timer;
        private int comboIndex;
        private bool nextHitBuffered;
        private bool isFollowUp;
        private ComboAction currentAction;
        private Vector2 bufferedInput;

        public PlayerAirAttackState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            player.ConsumeAirAttack();
            player.Movement.Stop();
            isFollowUp = false;
            StartHit(0, player.Reader.MoveInput);
        }

        public void Tick(){
            if (!isFollowUp) {
                bool landed = player.Movement.IsGrounded && player.Movement.VerticalVelocity <= 0f;

                if (landed) {
                    ComboAction followUp = currentAction.LandingFollowUp;

                    if (followUp != null && player.Hitbox.HasHit) {
                        isFollowUp = true;
                        StartAction(followUp);
                        return;
                    }

                    ReturnToGround();
                    return;
                }
            }

            if (player.Reader.AttackPressed) {
                nextHitBuffered = true;
                bufferedInput = player.Reader.MoveInput;
            }

            timer += Time.deltaTime;
            
            float limit = currentAction.LastsUntilLanding ? currentAction.LandingTimeout : currentAction.Duration;

            if (timer < limit) {
                return;
            }

            if (isFollowUp) {
                ReturnToGround();
                return;
            }

            if (nextHitBuffered && player.Hitbox.HasHit && player.MoveSet.Air.HasNextHit(comboIndex)) {
                StartHit(comboIndex + 1, bufferedInput);
                return;
            }

            player.StateMachine.ChangeState(player.AirState);
        }

        public void Exit(){
            player.Hitbox.Deactivate();
            player.GrabPoint.Drop();
            player.Movement.SetGravityScale(1f);
        }

        private void StartHit(int hitIndex, Vector2 input){
            comboIndex = hitIndex;
            nextHitBuffered = false;

            AttackDirection direction = AttackInput.ReadDirection(input, player.Visual.FacingDirection);
            StartAction(player.MoveSet.Air.Choose(hitIndex, direction));
        }

        private void StartAction(ComboAction action){
            currentAction = action;
            timer = 0f;

            Vector3 impulse = Vector3.right * (player.Visual.FacingDirection * action.SelfImpulse.x)
                              + Vector3.up * action.SelfImpulse.y;
            player.Movement.ApplyImpulse(impulse);
            player.Movement.SetGravityScale(action.GravityScale);

            player.Hitbox.Prepare(action);
            player.CharacterAnimator.Play(action.Animation.name);
        }

        private void ReturnToGround(){
            if (player.Reader.MoveInput != Vector2.zero) {
                player.StateMachine.ChangeState(player.WalkState);
            }
            else {
                player.StateMachine.ChangeState(player.IdleState);
            }
        }
    }
}