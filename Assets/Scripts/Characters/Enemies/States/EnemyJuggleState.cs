using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Enemies {
    public class EnemyJuggleState : EnemyHitReactionState {
        private bool isFalling;
        private float timer;
        private bool isSuspended;

        public EnemyJuggleState(EnemyController enemy) : base(enemy){ }
        
        public override void Enter(){
            enemy.Movement.Stop();
            enemy.Movement.StopFalling();
            enemy.Movement.ApplyImpulse(currentHit.Knockback);
            enemy.Movement.SetGravityScale(0f);

            timer = 0f;
            isSuspended = true;

            isFalling = enemy.Movement.VerticalVelocity <= 0f;
            if (isFalling)
                enemy.CharacterAnimator.Play(enemy.Animations.HurtAirFall, enemy.Animations.HurtAirFallLoop);
            else
                enemy.CharacterAnimator.Play(enemy.Animations.HurtAirRise);
        }

        public override void Tick(){
            if (enemy.Movement.HasLanded) {
                enemy.StateMachine.ChangeState(enemy.IdleState);
                return;
            }

            timer += Time.deltaTime;

            if (isSuspended && timer >= currentHit.Hitstun) {
                isSuspended = false;
                enemy.Movement.SetGravityScale(enemy.Toughness.JuggleGravityScale);
            }

            bool fallingNow = enemy.Movement.VerticalVelocity <= 0f;

            if (fallingNow && !isFalling) {
                isFalling = true;
                enemy.CharacterAnimator.Play(enemy.Animations.HurtAirFall, enemy.Animations.HurtAirFallLoop);
            }
        }

        public override void Exit(){
            enemy.Movement.SetGravityScale(1f);
        }
    }
}