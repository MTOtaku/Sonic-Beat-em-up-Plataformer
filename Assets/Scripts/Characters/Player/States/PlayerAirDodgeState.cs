using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerAirDodgeState : IState {
        private readonly PlayerController player;
        private float timer;

        public PlayerAirDodgeState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            player.AirActions.ConsumeDodge();
            player.Hurtbox.SetInvulnerable(true);

            Vector2 input = player.Reader.MoveInput;
            Vector3 direction = input != Vector2.zero
                ? new Vector3(input.x, 0f, input.y).normalized
                : Vector3.right * -player.Visual.FacingDirection;

            player.Movement.Stop();
            player.Movement.StopVertical();
            player.Movement.SetGravityScale(0f);
            player.Movement.ApplyImpulse(direction * player.MoveSet.AirDodgeForce);

            player.CharacterAnimator.Play(player.Animations.AirDodge);
            timer = 0f;
        }

        public void Tick(){
            timer += Time.deltaTime;

            if (timer >= player.MoveSet.AirDodgeDuration) {
                player.StateMachine.ChangeState(player.AirState);
            }
        }

        public void Exit(){
            player.Hurtbox.SetInvulnerable(false);
            player.Movement.SetGravityScale(1f);
        }
    }
}