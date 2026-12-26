using Combat;
using UnityEngine;
using Core.FSM;

namespace Characters.Enemies {
    public class EnemyHurtState : EnemyHitReactionState {
        private float timer;

        public EnemyHurtState(EnemyController enemy) : base(enemy){
        }

        public override void Enter(){
            enemy.Movement.Stop();
            enemy.Movement.ApplyImpulse(currentHit.Knockback);
            timer = 0f;
            enemy.CharacterAnimator.Play(enemy.Animations.Hurt);
        }

        public override void Tick(){
            timer += Time.deltaTime;
            if (timer >= currentHit.Hitstun) {
                enemy.StateMachine.ChangeState(enemy.IdleState);
            }
        }

        public override void Exit(){
        }
    }
}