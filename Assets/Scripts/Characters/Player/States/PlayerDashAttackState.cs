using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerDashAttackState : IState {
        private readonly PlayerController player;
        private ComboAction action;
        private float timer;
        private bool hasStopped;
        private bool comboQueued;

        public PlayerDashAttackState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            action = player.MoveSet.DashAttack;
            timer = 0f;
            hasStopped = false;
            comboQueued = false;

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

            // O primeiro acerto "gruda" o personagem no inimigo (golpes multi-hit não passam direto)
            if (action.StopOnHit && !hasStopped && player.Hitbox.HasHit) {
                hasStopped = true;
                player.Movement.Stop();
                player.Movement.ClearImpulse();
            }

            // InputBuffer 
            if (player.Reader.AttackPressed) {
                comboQueued = true;
            }

            if (timer < action.Duration) {
                return;
            }

            if (comboQueued && player.Hitbox.HasHit) {
                player.StateMachine.ChangeState(player.AttackState);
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