using UnityEngine;

namespace Characters.Enemies {
    public class EnemyLaunchState : EnemyHitReactionState {
        private float timer;
        private float hangDuration;
        private int airHits;
        private bool isThrown;
        private bool isFalling;
        private float fallSpeed;

        public EnemyLaunchState(EnemyController enemy) : base(enemy){ }

        public void SetThrown(bool thrown){
            isThrown = thrown;
        }

        public override void Enter(){
            if (enemy.Movement.IsGrounded)
                airHits = 0;

            enemy.Movement.Stop();
            enemy.Movement.StopFalling();
            enemy.Movement.ApplyImpulse(currentHit.Knockback);

            hangDuration = enemy.Toughness.HangTime * Mathf.Pow(enemy.Toughness.HangDecay, airHits);
            airHits++;

            enemy.Movement.SetGravityScale(enemy.Toughness.HangGravityScale);
            enemy.Movement.SetAirDeceleration(enemy.Toughness.AirDrag);
            timer = 0f;
            fallSpeed = 0f;

            isFalling = enemy.Movement.VerticalVelocity <= 0f;
            PlayAirAnimation();
        }

        public override void Tick(){
            timer += Time.deltaTime;
            if (!enemy.Movement.IsGrounded)
                fallSpeed = -enemy.Movement.VerticalVelocity;
            
            if (timer >= hangDuration)
                enemy.Movement.SetGravityScale(enemy.Toughness.AirGravityScale);

            if (isThrown && enemy.Movement.HitWall && enemy.Movement.HasKnockback) {
                airHits = 0;
                enemy.StunnedState.SetDuration(enemy.Toughness.WallStunDuration);
                enemy.StateMachine.ChangeState(enemy.StunnedState);
                return;
            }

            if (enemy.Movement.HasLanded) {
                airHits = 0;
                float remaining = currentHit.Hitstun - timer;
                enemy.KnockdownState.SetDuration(Mathf.Max(remaining, enemy.Toughness.MinKnockdownTime));
                enemy.KnockdownState.SetBounce(isThrown ? fallSpeed * enemy.Toughness.GroundBounceFactor : 0f);
                enemy.StateMachine.ChangeState(enemy.KnockdownState);
                return;
            }

            bool fallingNow = enemy.Movement.VerticalVelocity <= 0f;

            if (!isThrown && fallingNow && !isFalling) {
                isFalling = true;
                PlayAirAnimation();
            }
        }

        public override void Exit(){
            enemy.Movement.SetGravityScale(1f);
            enemy.Movement.ResetAirDeceleration();
        }

        private void PlayAirAnimation(){
            if (isThrown)
                enemy.CharacterAnimator.Play(enemy.Animations.HurtHighKnockback);
            else if (isFalling)
                enemy.CharacterAnimator.Play(enemy.Animations.HurtAirFall, enemy.Animations.HurtAirFallLoop);
            else
                enemy.CharacterAnimator.Play(enemy.Animations.HurtAirRise);
        }
    }
}