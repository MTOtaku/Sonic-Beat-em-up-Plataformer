using Characters.Shared;
using Core.FSM;
using UnityEngine;

namespace Characters.Enemies {
    public class EnemyWallSplatState : IState {
        private readonly EnemyController enemy;
        private float timer;
        
        public EnemyWallSplatState(EnemyController enemy){
            this.enemy = enemy;
        }
        
        public void Enter(){
            enemy.Movement.ApplyKnockback(Vector3.zero);
            enemy.CharacterAnimator.Play("Hurt"); // Temporario, depois criar uma de Stun
        }

        public void Tick(){
            timer += Time.deltaTime;
            if (timer > enemy.Toughness.WallStunDuration) {
                enemy.StateMachine.ChangeState(enemy.IdleState);
            }
        }

        public void Exit(){
            timer = 0f;
        }
    }
}