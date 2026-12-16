using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerSpinDashState : IState {
        private enum Phase { Charge, Dash }

        private readonly PlayerController player;
        private readonly SpinDashSpecial data;
        private Phase phase;
        private float timer;
        private float speed;
        private Vector3 direction;

        public PlayerSpinDashState(PlayerController player, SpinDashSpecial data){
            this.player = player;
            this.data = data;
        }

        public void Enter(){
            phase = Phase.Charge;
            timer = 0f;

            player.Movement.Stop();
            player.CharacterAnimator.Play(data.ChargeAnimation.name);
        }

        public void Tick(){
            switch (phase) {
                case Phase.Charge:
                    TickCharge();
                    break;

                case Phase.Dash:
                    TickDash();
                    break;
            }
        }

        public void Exit(){
            player.Hitbox.Deactivate();
            player.GrabPoint.Drop();
        }

        private void TickCharge(){
            timer += Time.deltaTime;
            player.Visual.FaceDirection(player.Reader.MoveInput.x);

            bool released = !player.Reader.SpecialHeld;

            if (released && timer >= data.MinChargeTime)
                Launch();
        }

        private void Launch(){
            phase = Phase.Dash;

            float charge = Mathf.Clamp01(timer / data.MaxChargeTime);
            speed = Mathf.Lerp(data.MinSpeed, data.MaxSpeed, charge);
            direction = Vector3.right * player.Visual.FacingDirection;

            // Igual ao Homing: a bola é o golpe do começo ao fim
            player.Hitbox.Prepare(data.DashAction);
            player.Hitbox.Activate();
            player.CharacterAnimator.Play(data.DashAction.Animation.name);
        }

        private void TickDash(){
            if (!player.Movement.IsGrounded) {
                player.StateMachine.ChangeState(player.AirState);
                return;
            }

            if (player.Movement.HitWall) {
                player.StateMachine.ChangeState(player.IdleState);
                return;
            }

            speed = Mathf.MoveTowards(speed, 0f, data.Deceleration * Time.deltaTime);

            if (speed <= data.EndSpeed) {
                player.StateMachine.ChangeState(player.IdleState);
                return;
            }

            player.Movement.ApplyImpulse(direction * speed);
        }
    }
}