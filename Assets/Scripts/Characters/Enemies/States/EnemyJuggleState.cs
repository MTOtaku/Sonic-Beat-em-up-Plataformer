using Combat;
using Core.FSM;

namespace Characters.Enemies {
    public class EnemyJuggleState : IState {
        private readonly EnemyController enemy;
        private HitData currentHit;
        private bool isFalling;

        public EnemyJuggleState(EnemyController enemy){
            this.enemy = enemy;
        }

        public void SetHit(HitData hit){
            currentHit = hit;
        }

        public void Enter(){
            enemy.Movement.Stop();
            enemy.Movement.ApplyImpulse(currentHit.Knockback);
            enemy.Movement.SetGravityScale(enemy.Toughness.JuggleGravityScale);

            isFalling = enemy.Movement.VerticalVelocity <= 0f;
            enemy.CharacterAnimator.Play(isFalling ? "Hurt_AirFall_Transition" : "Hurt_AirRise");
        }

        public void Tick(){
            bool landed = enemy.Movement.IsGrounded && enemy.Movement.VerticalVelocity <= 0f;

            if (landed) {
                enemy.StateMachine.ChangeState(enemy.IdleState);
                return;
            }

            bool fallingNow = enemy.Movement.VerticalVelocity <= 0f;

            if (fallingNow && !isFalling) {
                isFalling = true;
                enemy.CharacterAnimator.Play("Hurt_AirFall_Transition");
            }
        }

        public void Exit(){
            enemy.Movement.SetGravityScale(1f);
        }
    }
}