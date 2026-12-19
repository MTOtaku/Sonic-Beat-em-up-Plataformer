using Core.FSM;
using UnityEngine;

namespace Characters.Enemies {
    public class EnemyChaseState : IState {
        private readonly EnemyController enemy;

        public EnemyChaseState(EnemyController enemy){
            this.enemy = enemy;
        }

        public void Enter(){
            enemy.CharacterAnimator.Play(enemy.Animations.Walk);
        }

        public void Tick(){
            if (!enemy.CanSeeTarget || enemy.IsInAttackPosition) {
                enemy.StateMachine.ChangeState(enemy.IdleState);
                return;
            }

            Vector3 toTarget = enemy.ToTarget;

            float moveX = Mathf.Abs(toTarget.x) > enemy.AttackRangeX ? Mathf.Sign(toTarget.x) : 0f;
            float moveZ = Mathf.Clamp(toTarget.z * 4f, -1f, 1f);

            enemy.Movement.Move(new Vector2(moveX, moveZ));

            if (Mathf.Abs(toTarget.x) > 0.1f) {
                enemy.Visual.FaceTarget(enemy.Target.position);
            }
        }

        public void Exit(){
            enemy.Movement.Stop();
        }
    }
}