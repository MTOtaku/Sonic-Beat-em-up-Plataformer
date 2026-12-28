using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerQuickStepState : IState {
        private readonly PlayerController player;
        private Vector2 direction;
        private float timer;
        private float readyTime;

        public bool IsReady => Time.time >= readyTime;

        public PlayerQuickStepState(PlayerController player){
            this.player = player;
        }

        public void SetDirection(Vector2 stepDirection){
            direction = stepDirection;
        }

        public void Enter(){
            timer = 0f;

            player.Movement.Stop();
            player.Hurtbox.SetInvulnerable(player.Movement.Stats.QuickStepInvulnerability > 0f);

            if (direction.x != 0f)
                player.Visual.FaceDirection(direction.x);

            Vector3 worldDirection = new Vector3(direction.x, 0f, direction.y);
            player.Movement.ApplyImpulse(worldDirection * player.Movement.Stats.QuickStepSpeed);
            player.CharacterAnimator.Play(player.Animations.QuickStep);
        }

        public void Tick(){
            if (!player.Movement.IsGrounded) {
                player.StateMachine.ChangeState(player.AirState);
                return;
            }

            timer += Time.deltaTime;

            if (timer >= player.Movement.Stats.QuickStepInvulnerability)
                player.Hurtbox.SetInvulnerable(false);

            if (timer < player.Movement.Stats.QuickStepDuration)
                return;

            bool isSideStep = direction.x != 0f;
            bool stillHolding = player.Reader.MoveInput.x * direction.x > 0.5f;

            if (isSideStep && stillHolding) {
                player.RunState.SetDirection(direction.x);
                player.StateMachine.ChangeState(player.RunState);
                return;
            }

            player.ReturnToNeutral();
        }

        public void Exit(){
            player.Hurtbox.SetInvulnerable(false);
            readyTime = Time.time + player.Movement.Stats.QuickStepCooldown;
        }
    }
}