using Combat;
using UnityEngine;
using Core.FSM;

namespace Characters.Player {
    public class PlayerAttackState : IState {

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

            ComboAction currentHit = player.GroundCombo[comboIndex];

            if (timer < currentHit.Duration) {
                return;
            }

            bool hasNextHit = comboIndex < player.GroundCombo.Length - 1;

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

            ComboAction currentHit = player.GroundCombo[comboIndex];
            player.Hitbox.Activate(currentHit);
            player.CharacterAnimator.Play(currentHit.Animation.name);

            Debug.Log($"Golpe {comboIndex + 1}: {currentHit.name}");
        }
    }
}