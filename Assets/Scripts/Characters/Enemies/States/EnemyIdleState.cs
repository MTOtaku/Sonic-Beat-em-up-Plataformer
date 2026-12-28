using UnityEngine;
using Core.FSM;

namespace Characters.Enemies {
    public class EnemyIdleState : IState {
        private readonly EnemyController enemy;

        public EnemyIdleState(EnemyController enemy){
            this.enemy = enemy;
        }

        public void Enter(){
            enemy.Movement.Move(Vector2.zero); // alterado para ficar igual o do player
            
            enemy.CharacterAnimator.Play(enemy.Animations.Idle);
        }

        public void Tick(){
            if (!enemy.CanSeeTarget) {
                return;
            }

            if (enemy.IsInAttackPosition) {
                if (enemy.CanAttack) {
                    enemy.StateMachine.ChangeState(enemy.AttackState);
                    return;
                }
            }
            else if (enemy.IsFarFromAttackPosition || enemy.CanAttack) {
                enemy.StateMachine.ChangeState(enemy.ChaseState);
                return;
            }

            if (Mathf.Abs(enemy.ToTarget.x) > 0.1f) {
                enemy.Visual.FaceTarget(enemy.Target.position);
            }
        }

        public void Exit(){
        }
    }
}