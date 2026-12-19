using Core.FSM;
using UnityEngine;

namespace Characters.Enemies {
    public class EnemyStunnedState : IState {
        private readonly EnemyController enemy;
        private float timer;
        private bool isOnGround;
        private float duration;

        public EnemyStunnedState(EnemyController enemy){
            this.enemy = enemy;
        }

        public void Enter(){
            enemy.Movement.ApplyImpulse(Vector3.zero);
            timer = 0f;

            isOnGround = enemy.Movement.IsGrounded;
            enemy.CharacterAnimator.Play(isOnGround ? enemy.Animations.StunGround : enemy.Animations.StunAir);
        }

        public void SetDuration(float stunDuration){
            duration = stunDuration;
        }

        public void Tick(){
            timer += Time.deltaTime;

            if (timer >= duration) {
                enemy.StateMachine.ChangeState(enemy.IdleState);
                return;
            }

            if (enemy.Movement.IsGrounded && !isOnGround) {
                isOnGround = true;
                enemy.CharacterAnimator.Play(enemy.Animations.StunGround);
            }
        }

        public void Exit(){
        }
    }
}