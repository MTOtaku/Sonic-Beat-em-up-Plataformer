using Core.FSM;
using UnityEngine;

namespace Characters.Enemies {
    public class EnemyKnockdownState : IState {
        private readonly EnemyController enemy;
        private float duration;
        private float timer;
        private bool isGettingUp;

        public EnemyKnockdownState(EnemyController enemy){
            this.enemy = enemy;
        }

        public void SetDuration(float knockdownDuration){
            duration = knockdownDuration;
        }

        public void Enter(){
            timer = 0f;
            isGettingUp = false;

            enemy.Hurtbox.SetInvulnerable(true);
            enemy.CharacterAnimator.Play(enemy.Animations.Knockdown);
        }

        public void Tick(){
            timer += Time.deltaTime;

            if (!isGettingUp) {
                if (timer < duration)
                    return;

                if (enemy.Animations.GetUp == null) {
                    enemy.StateMachine.ChangeState(enemy.IdleState);
                    return;
                }

                isGettingUp = true;
                timer = 0f;
                enemy.CharacterAnimator.Play(enemy.Animations.GetUp);
                return;
            }

            if (timer >= enemy.Animations.GetUp.length)
                enemy.StateMachine.ChangeState(enemy.IdleState);
        }

        public void Exit(){
            enemy.Hurtbox.SetInvulnerable(false);
        }
    }
}