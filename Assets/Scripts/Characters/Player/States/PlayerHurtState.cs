using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerHurtState : IState {
        private readonly PlayerController player;
        private float timer;
        private HitData currentHit;


        public PlayerHurtState(PlayerController player){
            this.player = player;
        }

        public void SetHit(HitData hit){
            currentHit = hit;
        }

        public void Enter(){
            player.Movement.Stop();
            player.Movement.ApplyImpulse(currentHit.Knockback);
            timer = 0f;
            player.CharacterAnimator.Play(player.Animations.Hurt);
        }

        public void Tick(){
            timer += Time.deltaTime;

            if (timer < currentHit.Hitstun) {
                return;
            }

            if (!player.Movement.IsGrounded) {
                player.StateMachine.ChangeState(player.AirState);
                return;
            }

            player.StateMachine.ChangeState(player.Reader.MoveInput != Vector2.zero ? player.WalkState : player.IdleState);
        }


        public void Exit(){
        }
    }
}

