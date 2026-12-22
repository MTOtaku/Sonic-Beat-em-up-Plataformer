using Core.FSM;
using UnityEngine;

namespace Characters.Enemies {
    public class EnemyKnockdownState : IState {
        private readonly EnemyController enemy;
        private float duration;
        private float timer;
        private bool isGettingUp;
        private float bounceSpeed;
        private float fallSpeed;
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

            if (bounceSpeed >= enemy.Toughness.MinGroundBounceSpeed)
                StartBounce(bounceSpeed);
            else
                LieDown();

            bounceSpeed = 0f;
        }

        public void Tick(){
            if (isBouncing) {
                TickBounce();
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
            enemy.Movement.ResetAirDeceleration();
        }
        
        private void StartBounce(float speed){
            isBouncing = true;
            fallSpeed = 0f;

            enemy.Movement.SetVerticalVelocity(speed);
            enemy.Movement.ScaleImpulse(enemy.Toughness.BounceHorizontalKeep);
            enemy.Movement.SetAirDeceleration(enemy.Toughness.AirDrag);
            enemy.CharacterAnimator.Play(enemy.Animations.GroundBounce);
        }

        private void TickBounce(){
            if (!enemy.Movement.IsGrounded)
                fallSpeed = -enemy.Movement.VerticalVelocity;

            if (!enemy.Movement.HasLanded)
                return;

            float nextBounce = fallSpeed * enemy.Toughness.GroundBounceFactor;

            if (nextBounce >= enemy.Toughness.MinGroundBounceSpeed)
                StartBounce(nextBounce);
            else
                LieDown();
        }

        private void LieDown(){
            isBouncing = false;
            enemy.Movement.ResetAirDeceleration();
            enemy.CharacterAnimator.Play(enemy.Animations.Knockdown);
        }
    }
}