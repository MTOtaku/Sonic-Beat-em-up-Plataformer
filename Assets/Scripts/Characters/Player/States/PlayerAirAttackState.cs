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
            player.AirActions.ConsumeAttack();
            //player.Movement.Stop(); // tirei temporariamente para testar no run(talvez até mantenha sem)
            isFollowUp = false;
            StartHit(0, player.Reader.MoveInput);
        }

        public void Tick(){
            if (!isFollowUp) {
                if (player.Movement.HasLanded) {
                    ComboAction followUp = currentAction.LandingFollowUp;

                    if (followUp != null && player.Hitbox.HasHit) {
                        isFollowUp = true;
                        StartAction(followUp);
                        return;
                    }

                    player.ReturnToNeutral();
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
                player.ReturnToNeutral();
                return;
            }

            if (nextHitBuffered && player.Hitbox.HasHit && player.MoveSet.Air.HasNextHit(comboIndex)) {
                StartHit(comboIndex + 1, bufferedInput);
                return;
            }

            player.StateMachine.ChangeState(player.AirState);
        }

        public void Exit(){
            player.EndAttack();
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

            player.ApplySelfImpulse(action.SelfImpulse);
            player.Movement.SetGravityScale(action.GravityScale);

            player.Hitbox.Prepare(action);
            player.CharacterAnimator.Play(action.Animation);
        }
    }
}