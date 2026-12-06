using UnityEngine;
using Core.FSM;
using Combat;

namespace Characters.Player {
    public class PlayerAttackState : IState {

        private const float Duration = 0.4f;   // temporário

        private readonly PlayerController player;
        private float timer;

        public PlayerAttackState(PlayerController player){
            this.player = player;
        }
        
        
        
        public void Enter(){
            player.Movement.Stop();
            timer = 0f;
            player.Hitbox.Activate();
        }

        public void Tick(){
            timer += Time.deltaTime;

            if (timer >= Duration) {
                if (player.Reader.MoveInput != Vector2.zero) {
                    player.StateMachine.ChangeState(player.WalkState);
                }
                else {
                    player.StateMachine.ChangeState(player.IdleState);
                }
                return;
            }
        }

        public void Exit(){
            player.Hitbox.Deactivate();
        }
    }
}