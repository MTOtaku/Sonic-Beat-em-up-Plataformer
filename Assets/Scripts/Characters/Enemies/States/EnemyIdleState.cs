using UnityEngine;
using Core.FSM;

namespace Characters.Enemies {
    public class EnemyIdleState : IState {
        private readonly EnemyController enemy;
        
        public EnemyIdleState(EnemyController enemy){
            this.enemy = enemy;
        }
        public void Enter(){
            enemy.Movement.Stop();
            enemy.CharacterAnimator.Play("Idle");
        }

        public void Tick(){
            if (enemy.CanSeeTarget && enemy.IsFarFromAttackPosition) {
                enemy.StateMachine.ChangeState(enemy.ChaseState);
            }
        }

        public void Exit(){
            
        }
    }
}