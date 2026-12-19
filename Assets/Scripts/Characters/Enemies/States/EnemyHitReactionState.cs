using Combat;
using Core.FSM;

namespace Characters.Enemies {
    public abstract class EnemyHitReactionState : IState {
        protected readonly EnemyController enemy;
        protected HitData currentHit;

        protected EnemyHitReactionState(EnemyController enemy){
            this.enemy = enemy;
        }

        public void SetHit(HitData hit){
            currentHit = hit;
        }

        public abstract void Enter();
        public abstract void Tick();
        public abstract void Exit();
    }
}