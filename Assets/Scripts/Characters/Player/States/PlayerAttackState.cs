using Combat;
using UnityEngine;
using Core.FSM;

namespace Characters.Player {
    public class PlayerAttackState : IState {
        private readonly PlayerController player;
        private float timer;
        private int comboIndex;
        private bool nextHitBuffered;
        private ComboAction currentAction;
        private Vector2 bufferedInput;

        public PlayerAttackState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            player.Movement.Stop();
            StartHit(0, player.Reader.MoveInput);
        }

        public void Tick(){
            if (player.Reader.AttackPressed) {
                nextHitBuffered = true;
                bufferedInput = player.Reader.MoveInput;
            }

            timer += Time.deltaTime;

            if (timer < currentAction.Duration) {
                return;
            }

            bool hasNextHit = comboIndex < player.MoveSet.Ground.Length - 1;

            if (nextHitBuffered && hasNextHit) {
                StartHit(comboIndex + 1, bufferedInput);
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
            player.GrabPoint.Drop();
        }

        private void StartHit(int hitIndex, Vector2 input){
            comboIndex = hitIndex;
            timer = 0f;
            nextHitBuffered = false;

            AttackDirection direction = AttackInput.ReadDirection(input, player.Visual.FacingDirection);


            currentAction = player.MoveSet.Ground.Choose(hitIndex, direction);

            player.Hitbox.Prepare(currentAction);
            player.CharacterAnimator.Play(currentAction.Animation.name);

            Debug.Log($"Golpe {comboIndex + 1}: {currentAction.name}");
        }
    }
}