using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerParryState : IState {
        private const float CounterWindow = 0.4f;

        private readonly PlayerController player;
        private float timer;
        private bool isCountering;
        private ComboAction counter;

        public PlayerParryState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            player.Movement.Stop();
            player.Guard.StartGuard();
            player.CharacterAnimator.Play(player.Animations.Parry);

            timer = 0f;
            isCountering = false;
        }

        public void Tick(){
            timer += Time.deltaTime;

            if (isCountering) {
                if (timer >= counter.Duration) {
                    ReturnToNeutral();
                }
                return;
            }

            counter = player.MoveSet.CounterAttack;

            if (player.Reader.AttackPressed && counter != null) {
                StartCounter();
                return;
            }

            if (timer >= CounterWindow) {
                ReturnToNeutral();
            }
        }

        public void Exit(){
            player.Guard.StopGuard();
            player.Hitbox.Deactivate();
            player.GrabPoint.Drop();
        }

        private void StartCounter(){
            isCountering = true;
            timer = 0f;
            player.Guard.StopGuard();

            player.Hitbox.Prepare(counter);
            player.CharacterAnimator.Play(counter.Animation);
        }

        private void ReturnToNeutral(){
            if (player.Reader.BlockHeld) {
                player.StateMachine.ChangeState(player.BlockState);
                return;
            }

            player.StateMachine.ChangeState(player.Reader.MoveInput != Vector2.zero ? player.WalkState : player.IdleState);
        }
    }
}