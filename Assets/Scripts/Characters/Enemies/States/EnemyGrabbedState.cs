using Combat;
using Core.FSM;

namespace Characters.Enemies {
    public class EnemyGrabbedState : IState {
        private readonly EnemyController enemy;
        private HitData currentHit;
        private GrabPoint grabPoint;

        public EnemyGrabbedState(EnemyController enemy){
            this.enemy = enemy;
        }

        public void SetHit(HitData hit){
            currentHit = hit;
        }

        public void Enter(){
            enemy.Movement.Stop();
            AttachTo(currentHit.GrabPoint);
            enemy.CharacterAnimator.Play("Hurt"); // temporário: animação de agarrado
        }

        public void Tick(){ }

        public void Exit(){
            DetachFromGrabPoint();
            enemy.Movement.Detach();
        }

        private void AttachTo(GrabPoint point){
            grabPoint = point;
            grabPoint.Released += OnReleased;
            grabPoint.Dropped += OnDropped;
            grabPoint.HandedOff += OnHandedOff;
            enemy.Movement.AttachTo(grabPoint.transform);
            grabPoint.AnimationRequested += OnAnimationRequested;
        }

        private void DetachFromGrabPoint(){
            grabPoint.Released -= OnReleased;
            grabPoint.Dropped -= OnDropped;
            grabPoint.HandedOff -= OnHandedOff;
            grabPoint.AnimationRequested -= OnAnimationRequested;
        }

        private void OnHandedOff(GrabPoint newPoint){
            DetachFromGrabPoint();
            AttachTo(newPoint);
        }

        private void OnReleased(){
            enemy.ThrownState.SetHit(currentHit);
            enemy.StateMachine.ChangeState(enemy.ThrownState);
            enemy.Health.TakeDamage(currentHit.Damage);
        }

        private void OnDropped(){
            enemy.StateMachine.ChangeState(enemy.IdleState);
        }
        
        private void OnAnimationRequested(string stateName){
            enemy.CharacterAnimator.Play(stateName);
        }
    }
}