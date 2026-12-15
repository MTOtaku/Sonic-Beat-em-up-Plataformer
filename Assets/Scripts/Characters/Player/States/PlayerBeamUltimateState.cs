using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerBeamUltimateState : IState {
        private enum Phase { Startup, Firing, Recovery }

        private readonly PlayerController player;
        private readonly BeamUltimate data;
        private Phase phase;
        private float timer;
        private AttackArea beam;

        public PlayerBeamUltimateState(PlayerController player, BeamUltimate data){
            this.player = player;
            this.data = data;
        }

        public void Enter(){
            phase = Phase.Startup;
            timer = 0f;

            player.Movement.Stop();
            player.Movement.StopVertical();
            player.Movement.SetGravityScale(0f);
            player.Hurtbox.SetInvulnerable(true);

            player.CharacterAnimator.Play(data.StartupAnimation.name);
        }

        public void Tick(){
            timer += Time.deltaTime;

            switch (phase) {
                case Phase.Startup:
                    if (timer >= data.StartupAnimation.length)
                        Fire();
                    break;

                case Phase.Firing:
                    break;

                case Phase.Recovery:
                    if (data.RecoveryAnimation == null || timer >= data.RecoveryAnimation.length)
                        ReturnToNeutral();
                    break;
            }
        }

        public void Exit(){
            if (beam != null) {
                beam.Finished -= OnBeamFinished;
                Object.Destroy(beam.gameObject);
                beam = null;
            }

            player.Hurtbox.SetInvulnerable(false);
            player.Movement.SetGravityScale(1f);
        }

        private void Fire(){
            phase = Phase.Firing;
            timer = 0f;

            Vector3 spawnPosition = player.transform.position
                                    + Vector3.right * (player.Visual.FacingDirection * data.SpawnOffset.x)
                                    + Vector3.up * data.SpawnOffset.y;

            beam = Object.Instantiate(data.BeamPrefab, spawnPosition, player.Visual.Rotation);
            beam.Finished += OnBeamFinished;
            beam.Begin();

            player.CharacterAnimator.Play(data.FiringAnimation.name);
        }

        private void OnBeamFinished(){
            beam.Finished -= OnBeamFinished;
            beam = null;

            phase = Phase.Recovery;
            timer = 0f;

            if (data.RecoveryAnimation != null)
                player.CharacterAnimator.Play(data.RecoveryAnimation.name);
        }

        private void ReturnToNeutral(){
            if (player.Movement.IsGrounded)
                player.StateMachine.ChangeState(player.IdleState);
            else
                player.StateMachine.ChangeState(player.AirState);
        }
    }
}