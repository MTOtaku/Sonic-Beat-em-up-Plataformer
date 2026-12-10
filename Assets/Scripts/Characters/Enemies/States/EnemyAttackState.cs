using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Enemies {
    public class EnemyAttackState : IState {
        private readonly EnemyController enemy;
        private ComboAction currentAction;
        private float timer;

        public EnemyAttackState(EnemyController enemy){
            this.enemy = enemy;
        }

        public void Enter(){
            enemy.Movement.Stop();
            enemy.Visual.FaceTarget(enemy.Target.position);

            currentAction = enemy.MoveSet.Ground.Combo[0];
            timer = 0f;

            enemy.Hitbox.Prepare(currentAction);
            enemy.CharacterAnimator.Play(currentAction.Animation.name);
        }

        public void Tick(){
            timer += Time.deltaTime;

            if (timer >= currentAction.Duration) {
                enemy.StateMachine.ChangeState(enemy.IdleState);
            }
        }

        public void Exit(){
            enemy.Hitbox.Deactivate();
            enemy.StartAttackCooldown();
        }
    }
}