using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerCinematicUltimateState : IState {
        private readonly PlayerController player;
        private readonly CinematicUltimate data;
        private float timer;
        private bool isCinematic;
        private CinematicSequence sequence;

        public PlayerCinematicUltimateState(PlayerController player, CinematicUltimate data){
            this.player = player;
            this.data = data;
        }

        public void Enter(){
            timer = 0f;
            isCinematic = false;

            player.Movement.Stop();
            player.Movement.StopVertical();
            player.Movement.SetGravityScale(0f);
            player.AnimationEvents.DashRequested += OnDash;

            if (!data.StartupAction.ImpulseOnDashEvent)
                player.ApplySelfImpulse(data.StartupAction.SelfImpulse);

            if (data.InvulnerableStartup)
                player.Hurtbox.SetInvulnerable(true);

            player.Hitbox.Prepare(data.StartupAction);
            player.CharacterAnimator.Play(data.StartupAction.Animation);
        }

        public void Tick(){
            timer += Time.deltaTime;

            if (!isCinematic) {
                if (player.Hitbox.HasHit) {
                    StartCinematic();
                    return;
                }

                if (timer >= data.StartupAction.Duration)
                    ReturnToNeutral();

                return;
            }

            if (timer >= sequence.MaxDuration)
                ReturnToNeutral();
        }

        public void Exit(){
            player.AnimationEvents.DashRequested -= OnDash;

            if (sequence != null) {
                sequence.Finished -= ReturnToNeutral;
                sequence.GrabPoint.Drop();
                Object.Destroy(sequence.gameObject);
                sequence = null;
            }

            player.Visual.SetVisible(true);
            player.Hitbox.Deactivate();
            player.GrabPoint.Drop();
            player.Hurtbox.SetInvulnerable(false);
            player.Movement.SetGravityScale(1f);
        }

        private void OnDash(){
            if (isCinematic || !data.StartupAction.ImpulseOnDashEvent)
                return;

            player.ApplySelfImpulse(data.StartupAction.SelfImpulse);
        }

        private void StartCinematic(){
            isCinematic = true;
            timer = 0f;

            player.Movement.ClearImpulse();
            player.Hitbox.Deactivate();
            player.Hurtbox.SetInvulnerable(true);

            sequence = Object.Instantiate(data.CinematicPrefab,
                player.transform.position,
                player.Visual.Rotation);
            sequence.Finished += ReturnToNeutral;

            player.GrabPoint.HandOff(sequence.GrabPoint);
            player.Visual.SetVisible(false);
            player.CharacterAnimator.Play(player.Animations.Idle); // tira o player da UltimateHitStart, pra os eventos dela não religarem a hitbox durante a cinemática
        }

        private void ReturnToNeutral(){
            if (player.Movement.IsGrounded)
                player.StateMachine.ChangeState(player.IdleState);
            else
                player.StateMachine.ChangeState(player.AirState);
        }
    }
}