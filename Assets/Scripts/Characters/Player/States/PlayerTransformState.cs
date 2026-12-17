using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerTransformState : IState {
        private readonly PlayerController player;
        private readonly TransformationUltimate data;
        private float timer;

        public PlayerTransformState(PlayerController player, TransformationUltimate data){
            this.player = player;
            this.data = data;
        }

        public void Enter(){
            timer = 0f;

            player.Movement.Stop();
            player.Movement.ClearImpulse();
            player.Movement.StopVertical();
            player.Movement.SetGravityScale(0f);
            player.Hurtbox.SetInvulnerable(true);

            player.CharacterAnimator.Play(data.TransformAnimation.name);
        }

        public void Tick(){
            timer += Time.deltaTime;

            if (timer < data.TransformAnimation.length)
                return;

            player.FormHandler.Apply(data);

            if (player.Movement.IsGrounded)
                player.StateMachine.ChangeState(player.IdleState);
            else
                player.StateMachine.ChangeState(player.AirState);
        }

        public void Exit(){
            player.Hurtbox.SetInvulnerable(false);
            player.Movement.SetGravityScale(1f);
        }
    }
}