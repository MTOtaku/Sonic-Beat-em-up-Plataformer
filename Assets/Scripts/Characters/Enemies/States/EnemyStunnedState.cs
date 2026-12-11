using Core.FSM;
using UnityEngine;

namespace Characters.Enemies {
    public class EnemyStunnedState : IState {

        // temporários: trocar pelos nomes das animações quando existirem
        private const string AirStunAnimation = "Hurt";
        private const string GroundStunAnimation = "Hurt";

        private readonly EnemyController enemy;
        private float timer;
        private bool isOnGround;
        private float duration;

        public EnemyStunnedState(EnemyController enemy){
            this.enemy = enemy;
        }

        public void Enter(){
            enemy.Movement.ApplyImpulse(Vector3.zero);
            timer = 0f;

            isOnGround = enemy.Movement.IsGrounded;
            enemy.CharacterAnimator.Play(isOnGround ? GroundStunAnimation : AirStunAnimation);
        }
        
        public void SetDuration(float stunDuration){
            duration = stunDuration;
        }
        public void Tick(){
            timer += Time.deltaTime;

            if (timer >= duration) {
                enemy.StateMachine.ChangeState(enemy.IdleState);
                return;
            }

            if (enemy.Movement.IsGrounded && !isOnGround) {
                isOnGround = true;
                enemy.CharacterAnimator.Play(GroundStunAnimation);
            }
        }

        public void Exit(){ }
    }
}