using Combat;
using UnityEngine;
using Core.FSM;

namespace Characters.Player {
    public class PlayerMeleeSpecialState : IState {
        private readonly PlayerController player;
        private readonly ComboAction currentAction;
        private float timer;

        public PlayerMeleeSpecialState(PlayerController player, ComboAction currentAction){
            this.player = player;
            this.currentAction = currentAction;
        }
        
        public void Enter(){
            player.Movement.Stop();
            player.Movement.ApplyImpulse(currentAction.Knockback); 
            player.Movement.SetGravityScale(currentAction.GravityScale);
            player.Hitbox.Activate();
            player.CharacterAnimator.Play(""); // aqui eu teria que colocar um nome especifico ou pode ser linkada pelo editor?
            timer = 0f;
        }

        public void Tick(){
           timer += Time.deltaTime;

           if (timer > currentAction.Duration) {
               if (player.Movement.IsGrounded) {
                   player.StateMachine.ChangeState(player.Reader.MoveInput != Vector2.zero ? player.WalkState : player.IdleState);
                   return;
               }
               player.StateMachine.ChangeState(player.AirState);
           }
        }

        public void Exit(){
           player.Hitbox.Deactivate();
           player.GrabPoint.Drop();
           player.Movement.SetGravityScale(1);
        }
        
    }
}