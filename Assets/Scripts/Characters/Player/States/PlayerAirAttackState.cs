using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerAirAttackState : IState {
        private readonly PlayerController player;
        private float timer;
        private int comboIndex;
        private bool nextHitBuffered;
        private ComboAction currentAction;
        private Vector2 bufferedInput;

        public PlayerAirAttackState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            player.ConsumeAirAttack();
            player.Movement.Stop();
            StartHit(0, player.Reader.MoveInput);
        }

        public void Tick(){
            bool landed = player.Movement.IsGrounded && player.Movement.VerticalVelocity <= 0f;

            if (landed) {
                ReturnToGround();
                return;
            }

            if (player.Reader.AttackPressed) {
                nextHitBuffered = true;
                bufferedInput = player.Reader.MoveInput;
            }

            timer += Time.deltaTime;

            if (timer < currentAction.Duration) {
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
            timer = 0f;
            nextHitBuffered = false;

            AttackDirection direction = AttackInput.ReadDirection(input, player.Visual.FacingDirection);
            currentAction = player.MoveSet.Air.Choose(hitIndex, direction);

            Vector3 impulse = Vector3.right * (player.Visual.FacingDirection * currentAction.SelfImpulse.x)
                              + Vector3.up * currentAction.SelfImpulse.y;
            player.Movement.ApplyImpulse(impulse);
            
            player.Movement.SetGravityScale(currentAction.GravityScale);
            
            player.Hitbox.Prepare(currentAction);
            player.CharacterAnimator.Play(currentAction.Animation.name);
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