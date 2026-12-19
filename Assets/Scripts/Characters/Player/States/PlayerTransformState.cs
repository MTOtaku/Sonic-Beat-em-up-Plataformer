using Combat;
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

            player.Movement.Freeze();
            player.Hurtbox.SetInvulnerable(true);

            player.CharacterAnimator.Play(data.TransformAnimation);
        }

        public void Tick(){
            timer += Time.deltaTime;

            if (timer < data.TransformAnimation.length)
                return;
            
            if (data.ShockwavePrefab != null) {
                AttackArea shockwave = Object.Instantiate(data.ShockwavePrefab, player.transform.position, player.Visual.Rotation);
                shockwave.Begin();
            }
            
            player.FormHandler.Apply(data);
            player.ReturnToNeutral();
        }

        public void Exit(){
            player.Hurtbox.SetInvulnerable(false);
            player.Movement.SetGravityScale(1f);
        }
    }
}