using Combat;
using UnityEngine;
using Core.FSM;

namespace Characters.Enemies {
    public class EnemyHurtState : IState {
        private readonly EnemyController enemy;
        private float timer;
        private HitData currentHit;


        public EnemyHurtState(EnemyController enemy){
            this.enemy = enemy;
        }

        public void SetHit(HitData hit){
            currentHit = hit;
        }

        public void Enter(){
            enemy.Movement.Stop();
            enemy.Movement.ApplyImpulse(currentHit.Knockback);
            timer = 0f;
            enemy.CharacterAnimator.Play(enemy.Animations.Hurt);
        }

        public void Tick(){
            timer += Time.deltaTime;
            if (timer >= currentHit.Hitstun) {
                enemy.StateMachine.ChangeState(enemy.IdleState);
            }
        }

        public void Exit(){
        }
    }
}