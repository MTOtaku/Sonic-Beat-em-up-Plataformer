using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerMeleeSpecialState : IState {
        private readonly PlayerController player;
        private readonly ComboAction currentAction;
        private float timer;

        public PlayerMeleeSpecialState(PlayerController player, ComboAction currentAction){
            this.player = player;
            this.currentAction = currentAction;
        }

        public void Enter(){
            player.Movement.Stop();

            Vector3 impulse = Vector3.right * (player.Visual.FacingDirection * currentAction.SelfImpulse.x)
                              + Vector3.up * currentAction.SelfImpulse.y;
            player.Movement.ApplyImpulse(impulse);
            player.Movement.SetGravityScale(currentAction.GravityScale);

            player.Hitbox.Prepare(currentAction);
            player.CharacterAnimator.Play(currentAction.Animation.name);
            timer = 0f;
        }

        public void Tick(){
            timer += Time.deltaTime;

            if (timer < currentAction.Duration) {
                return;
            }

            if (!player.Movement.IsGrounded) {
                player.StateMachine.ChangeState(player.AirState);
                return;
            }

            player.StateMachine.ChangeState(player.Reader.MoveInput != Vector2.zero ? player.WalkState : player.IdleState);
        }

        public void Exit(){
            player.Hitbox.Deactivate();
            player.GrabPoint.Drop();
            player.Movement.SetGravityScale(1f);
        }
    }
}