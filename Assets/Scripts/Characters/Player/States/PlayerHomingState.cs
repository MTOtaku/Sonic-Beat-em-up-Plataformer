using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerHomingState : IState {
        private readonly PlayerController player;
        private readonly HomingSpecial data;
        private Targetable target;
        private float timer;
        private bool isBouncing;
        
        public PlayerHomingState(PlayerController player, HomingSpecial data){
            this.player = player;
            this.data = data;
        }

        public void Enter(){
            target = player.LockOn.GetBestTarget();
            timer = 0f;
            isBouncing = false;

            player.Movement.Stop();
            player.Movement.StopVertical();
            player.Movement.SetGravityScale(0f);
            // Como o homing attack é um golpe do inicio ao fim, não precisa ativar a hitbox na animação
            player.Hitbox.Prepare(data.HitAction);
            player.Hitbox.Activate();
            player.CharacterAnimator.Play(data.HitAction.Animation.name);
        }

        public void Tick(){
            if (isBouncing) {
                timer += Time.deltaTime;

                if (timer >= data.BounceRecovery)
                    player.StateMachine.ChangeState(player.AirState);

                return;
            }
            
            if (player.Hitbox.HasHit) {
                Bounce();
                return;
            }

            if (target == null && player.Movement.IsGrounded) {
                Bounce();
                return;
            }

            timer += Time.deltaTime;

            if (timer >= data.MaxDuration) {
                player.StateMachine.ChangeState(player.AirState);
                return;
            }

            Vector3 direction = GetDirection();
            player.Visual.FaceDirection(direction.x);
            player.Movement.ApplyImpulse(direction * data.Speed);
        }

        public void Exit(){
            player.Hitbox.Deactivate();
            player.GrabPoint.Drop();
            player.Movement.SetGravityScale(1f);
        }

        private Vector3 GetDirection(){
            if (target != null && target.isActiveAndEnabled) {
                Vector3 aimPoint = target.transform.position + Vector3.up * data.TargetHeightOffset;
                return (aimPoint - player.transform.position).normalized;
            }

            Vector2 noTarget = data.NoTargetDirection.normalized;
            return new Vector3(noTarget.x * player.Visual.FacingDirection, noTarget.y, 0f);
        }

        private void Bounce(){
            isBouncing = true;
            timer = 0f;

            player.Hitbox.Deactivate();
            player.Movement.Stop();
            player.Movement.SetGravityScale(1f);
            player.Movement.StopVertical();
            player.ApplySelfImpulse(data.BounceImpulse);

            if (data.BounceAnimation != null)
                player.CharacterAnimator.Play(data.BounceAnimation.name);
        }
    }
}