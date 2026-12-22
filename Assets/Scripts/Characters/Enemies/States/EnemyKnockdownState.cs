using Core.FSM;
using UnityEngine;

namespace Characters.Enemies {
    public class EnemyKnockdownState : IState {
        private readonly EnemyController enemy;
        private float duration;
        private float timer;
        private bool isGettingUp;
        private float bounceSpeed;
        private bool isBouncing;
        
        public EnemyKnockdownState(EnemyController enemy){
            this.enemy = enemy;
        }

        public void SetDuration(float knockdownDuration){
            duration = knockdownDuration;
        }
        
        public void SetBounce(float speed){
            bounceSpeed = speed;
        }

        public void Enter(){
            timer = 0f;
            isGettingUp = false;
            enemy.Hurtbox.SetInvulnerable(true);

            isBouncing = bounceSpeed >= enemy.Toughness.MinGroundBounceSpeed;

            if (isBouncing) {
                enemy.Movement.SetVerticalVelocity(bounceSpeed);
                enemy.CharacterAnimator.Play(enemy.Animations.GroundBounce);
            }
            else {
                enemy.CharacterAnimator.Play(enemy.Animations.Knockdown);
            }

            bounceSpeed = 0f;
        }

        public void Tick(){
            if (isBouncing) {
                if (enemy.Movement.HasLanded) {
                    isBouncing = false;
                    enemy.CharacterAnimator.Play(enemy.Animations.Knockdown);
                }

                return;
            }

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