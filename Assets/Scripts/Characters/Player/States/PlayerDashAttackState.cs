using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerDashAttackState : IState {
        private readonly PlayerController player;
        private ComboAction action;
        private float timer;

        public PlayerDashAttackState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            action = player.MoveSet.DashAttack;
            timer = 0f;

            // Desliza de acordo com a corrida, freia pela RunBrakeDeceleration
            player.Movement.SetRunning(true);
            player.Movement.Move(Vector2.zero);

            player.ApplySelfImpulse(action.SelfImpulse);
            player.Movement.SetGravityScale(action.GravityScale);

            player.Hitbox.Prepare(action);
            player.CharacterAnimator.Play(action.Animation);
        }

        public void Tick(){
            timer += Time.deltaTime;

            if (timer < action.Duration) {
                return;
            }

            player.ReturnToNeutral();
        }

        public void Exit(){
            player.Movement.SetRunning(false);
            player.EndAttack();
        }
    }
}