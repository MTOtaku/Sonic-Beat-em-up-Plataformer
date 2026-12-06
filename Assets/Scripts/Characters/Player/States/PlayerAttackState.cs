using UnityEngine;
using Core.FSM;

namespace Characters.Player {
    public class PlayerAttackState : IState {
        // temporario, depois transformar em ComboAction
        private static readonly float[] Durations = { 0.3f, 0.3f, 0.5f };

        private readonly PlayerController player;
        private float timer;
        private int comboIndex;
        private bool nextHitBuffered;

        public PlayerAttackState(PlayerController player){
            this.player = player;
        }
        
        public void Enter(){
            player.Movement.Stop();
            StartHit(0);
        }

        public void Tick(){
            if (player.Reader.AttackPressed) {
                nextHitBuffered = true;
            }

            timer += Time.deltaTime;

            if (timer < Durations[comboIndex]) {
                return;
            }

            bool hasNextHit = comboIndex < Durations.Length - 1;

            if (nextHitBuffered && hasNextHit) {
                StartHit(comboIndex + 1);
                return;
            }

            if (player.Reader.MoveInput != Vector2.zero) {
                player.StateMachine.ChangeState(player.WalkState);
            }
            else {
                player.StateMachine.ChangeState(player.IdleState);
            }
        }

        public void Exit(){
            player.Hitbox.Deactivate();
        }

        private void StartHit(int hitIndex){
            comboIndex = hitIndex;
            timer = 0f;
            nextHitBuffered = false;
            player.Hitbox.Activate();
            Debug.Log($"Golpe {comboIndex + 1}");
        }
    }
}