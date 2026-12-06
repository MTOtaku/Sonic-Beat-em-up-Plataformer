using Combat;
using UnityEngine;
using Core.FSM;

namespace Characters.Enemies {
    public class EnemyHurtState : IState {

        private readonly EnemyController enemy;
        private float timer;
        
        public EnemyHurtState(EnemyController enemy){
            this.enemy = enemy;
        }
        
        public void Enter(){
            enemy.Movement.Stop();
            timer = 0f;
            Debug.Log("Inimigo em Estado Atordoado");
        }

        public void Tick(){
            timer += Time.deltaTime;
            if (timer >= 0.4f) { //este tempo posso colocar depois uma variavel de StunTimer que deve pegar uma propriedade de stun do ataque talvez
                enemy.StateMachine.ChangeState(enemy.IdleState);
            }
        }

        public void Exit(){

        }
    }
}