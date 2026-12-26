using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerMeleeSpecialState : IState {
        private readonly PlayerController player;
        private readonly ComboAction currentAction;
        private float timer;

        public PlayerMeleeSpecialState(PlayerController player, ComboAction currentAction){
            this.player = player;
            this.currentAction = currentAction;
        }

        public void Enter(){
            player.Movement.Stop();
            player.ApplySelfImpulse(currentAction.SelfImpulse);
            player.Movement.SetGravityScale(currentAction.GravityScale);

            player.Hitbox.Prepare(currentAction);
            player.CharacterAnimator.Play(currentAction.Animation);
            timer = 0f;
        }

        public void Tick(){
            timer += Time.deltaTime;

            if (timer < currentAction.Duration) {
                return;
            }

            player.ReturnToNeutral();
        }

        public void Exit(){
            player.EndAttack();
        }
    }
}