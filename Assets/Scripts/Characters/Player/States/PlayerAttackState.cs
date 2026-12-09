using Combat;
using UnityEngine;
using Core.FSM;

namespace Characters.Player {
    public class PlayerAttackState : IState {
        private readonly PlayerController player;
        private float timer;
        private int comboIndex;
        private bool nextHitBuffered;
        private ComboAction currentAction;
        private Vector2 bufferedInput;

        public PlayerAttackState(PlayerController player){
            this.player = player;
        }

        public void Enter(){
            player.Movement.Stop();
            StartHit(0, player.Reader.MoveInput);
        }

        public void Tick(){
            if (player.Reader.AttackPressed) {
                nextHitBuffered = true;
                bufferedInput = player.Reader.MoveInput;
            }

            timer += Time.deltaTime;

            if (timer < currentAction.Duration) {
                return;
            }

            bool hasNextHit = comboIndex < player.MoveSet.GroundCombo.Length - 1;

            if (nextHitBuffered && hasNextHit) {
                StartHit(comboIndex + 1, bufferedInput);
                return;
            }

            if (player.Reader.MoveInput != Vector2.zero) {
                player.StateMachine.ChangeState(player.WalkState);
            }
            else {
                player.StateMachine.ChangeState(player.IdleState);
            }
        }

        public void Exit(){
            player.Hitbox.Deactivate();
            player.GrabPoint.Release();
        }

        private void StartHit(int hitIndex, Vector2 input){
            comboIndex = hitIndex;
            timer = 0f;
            nextHitBuffered = false;

            AttackDirection direction = ReadDirection(input);


            currentAction = ChooseAction(hitIndex, direction);

            player.Hitbox.Prepare(currentAction);
            player.CharacterAnimator.Play(currentAction.Animation.name);

            Debug.Log($"Golpe {comboIndex + 1}: {currentAction.name}");
        }

        private AttackDirection ReadDirection(Vector2 input){
            if (input.sqrMagnitude < 0.25f) {
                return AttackDirection.Neutral;
            }

            if (Mathf.Abs(input.y) > Mathf.Abs(input.x)) {
                return input.y > 0 ? AttackDirection.Up : AttackDirection.Down;
            }

            bool holdingForward = input.x * player.Visual.FacingDirection > 0f;
            return holdingForward ? AttackDirection.Forward : AttackDirection.Back;
        }

        private ComboAction ChooseAction(int hitIndex, AttackDirection direction){
            MoveSet moveSet = player.MoveSet;
            bool isLastHit = hitIndex == moveSet.GroundCombo.Length - 1;

            if (!isLastHit) {
                return moveSet.GroundCombo[hitIndex];
            }

            ComboAction finisher = null;

            switch (direction) {
                case AttackDirection.Up:
                    finisher = moveSet.UpFinisher;
                    break;
                case AttackDirection.Forward:
                    finisher = moveSet.ForwardFinisher;
                    break;
                case AttackDirection.Back:
                    finisher = moveSet.BackFinisher;
                    break;
                case AttackDirection.Down:
                    finisher = moveSet.DownFinisher;
                    break;
            }

            return finisher != null ? finisher : moveSet.GroundCombo[hitIndex];
        }
    }
}