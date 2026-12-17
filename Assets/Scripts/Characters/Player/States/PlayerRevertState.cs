using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerRevertState : IState {
        private readonly PlayerController player;
        private readonly TransformationUltimate data;
        private float timer;
        private float duration;

        public PlayerRevertState(PlayerController player, TransformationUltimate data){
            this.player = player;
            this.data = data;
        }

        public void Enter(){
            timer = 0f;
            duration = data.RevertAnimation != null ? data.RevertAnimation.length : 0f;

            player.Movement.Stop();
            player.Movement.ClearImpulse();
            player.Hurtbox.SetInvulnerable(true);

            if (data.RevertAnimation != null)
                player.CharacterAnimator.Play(data.RevertAnimation.name);
        }

        public void Tick(){
            timer += Time.deltaTime;

            if (timer < duration)
                return;

            player.FormHandler.Revert();
            player.StateMachine.ChangeState(player.IdleState);
        }

        public void Exit(){
            player.Hurtbox.SetInvulnerable(false);
        }
    }
}