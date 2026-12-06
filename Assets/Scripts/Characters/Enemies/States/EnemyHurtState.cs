using Combat;
using UnityEngine;
using Core.FSM;

namespace Characters.Enemies {
    public class EnemyHurtState : IState {

        private readonly EnemyController enemy;
        private float timer;
        private const float HitstunDuration = 0.4f;
        private HitData hitValue;
        
        
        public EnemyHurtState(EnemyController enemy){
            this.enemy = enemy;
        }

        public void SetHit(HitData hit){
            hitValue = hit;
        }

    public void Enter(){
            enemy.Movement.Stop();
            timer = 0f;
            Debug.Log("Inimigo em Estado Atordoado");
        }

        public void Tick(){
            timer += Time.deltaTime;
            if (timer >= HitstunDuration) {
                enemy.StateMachine.ChangeState(enemy.IdleState);
            }
        }

        public void Exit(){

        }
    }
}