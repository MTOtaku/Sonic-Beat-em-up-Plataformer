using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public class PlayerSpinDashState : IState {
        private enum Phase {
            Charge,
            Dash,
            Braking,
            Reaccelerating,
            Recovery
        }

        private readonly PlayerController player;
        private readonly SpinDashSpecial data;
        private Phase phase;
        private float timer;
        private float speed;
        private float turnTargetSpeed;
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
                case Phase.Braking:
                    TickBraking();
                    break;
                case Phase.Reaccelerating:
                    TickReaccelerating();
                    break;
                case Phase.Recovery:
                    TickRecovery();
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

            if (player.Reader.SpecialHeld)
                return;

            if (timer < data.MinChargeTime) {
                player.StateMachine.ChangeState(player.IdleState);
                return;
            }

            Launch();
        }

        private void Launch(){
            phase = Phase.Dash;

            float charge = Mathf.InverseLerp(data.MinChargeTime, data.MaxChargeTime, timer);
            speed = Mathf.Lerp(data.MinSpeed, data.MaxSpeed, charge);
            float power = Mathf.Lerp(data.MinChargePower, 1f, charge);
            direction = Vector3.right * player.Visual.FacingDirection;

            player.Hitbox.Prepare(data.DashAction, power);
            player.Hitbox.Activate();
            player.CharacterAnimator.Play(data.DashAction.Animation.name);
        }

        private void TickDash(){
            if (ShouldStop())
                return;

            if (IsPressingBack()) {
                phase = Phase.Braking;
                turnTargetSpeed = speed * data.TurnSpeedKeep;
                return;
            }

            speed = Mathf.MoveTowards(speed, 0f, data.Deceleration * Time.deltaTime);

            if (speed <= data.EndSpeed) {
                EndDash();
                return;
            }

            Move();
        }

        private void TickBraking(){
            if (ShouldStop())
                return;

            speed = Mathf.MoveTowards(speed, 0f, data.TurnBrake * Time.deltaTime);

            if (speed <= 0f) {
                direction = -direction;
                player.Visual.FaceDirection(direction.x);
                player.Hitbox.Activate(); // na volta, pode acertar de novo quem já foi acertado
                phase = Phase.Reaccelerating;
            }

            Move();
        }

        private void TickReaccelerating(){
            if (ShouldStop())
                return;

            speed = Mathf.MoveTowards(speed, turnTargetSpeed, data.TurnAcceleration * Time.deltaTime);

            if (speed >= turnTargetSpeed)
                phase = Phase.Dash;

            Move();
        }

        private bool ShouldStop(){
            if (!player.Movement.IsGrounded) {
                player.StateMachine.ChangeState(player.AirState);
                return true;
            }

            if (player.Movement.HitWall) {
                EndDash();
                return true;
            }

            return false;
        }

        private bool IsPressingBack(){
            return player.Reader.MoveInput.x * direction.x < -0.5f;
        }

        private void Move(){
            float depth = player.Reader.MoveInput.y * data.SteerSpeed;
            player.Movement.ApplyImpulse(direction * speed + Vector3.forward * depth);
        }

        private void EndDash(){
            phase = Phase.Recovery;
            timer = 0f;

            player.Hitbox.Deactivate();

            if (data.RecoveryAnimation != null)
                player.CharacterAnimator.Play(data.RecoveryAnimation.name);
        }

        private void TickRecovery(){
            if (!player.Movement.IsGrounded) {
                player.StateMachine.ChangeState(player.AirState);
                return;
            }

            timer += Time.deltaTime;

            if (timer >= data.RecoveryTime)
                player.StateMachine.ChangeState(player.IdleState);
        }
    }
}