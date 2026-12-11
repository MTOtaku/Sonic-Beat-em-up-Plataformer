using Combat;
using Core.FSM;

namespace Characters.Enemies {
    public class EnemyThrownState : IState {
        private readonly EnemyController enemy;
        private HitData currentHit;

        public EnemyThrownState(EnemyController enemy){
            this.enemy = enemy;
        }

        public void SetHit(HitData hit){
            currentHit = hit;
        }

        public void Enter(){
            enemy.Movement.Stop();
            enemy.Movement.ApplyImpulse(currentHit.Knockback);
            enemy.CharacterAnimator.Play("Hurt_HighKnockback");
        }

        public void Tick(){
            bool landed = enemy.Movement.IsGrounded
                          && enemy.Movement.VerticalVelocity <= 0f
                          && !enemy.Movement.HasKnockback;
            if (enemy.Movement.HitWall && enemy.Movement.HasKnockback) {
                enemy.StunnedState.SetDuration(enemy.Toughness.WallStunDuration);
                enemy.StateMachine.ChangeState(enemy.StunnedState);
                return;
            }
            if (landed) {
                enemy.StateMachine.ChangeState(enemy.IdleState);
            }
        }

        public void Exit(){ }
    }
}