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
            // Me pergunto se vale apena deixar impossivel tomar outro golpe durante o grab, talvez eu queira deixar 
            // Para quando tiver 2 jogadores ou mais, um player poder agarrar o inimigo e o outro poder ajudar atacando o mesmo
            enemy.Hurtbox.SetInvulnerable(true);
            enemy.Movement.Stop();
            AttachTo(currentHit.GrabPoint);
            enemy.CharacterAnimator.Play(enemy.Animations.Grabbed);
        }

        public void Tick(){ }

        public void Exit(){
            // se eu mudar de ideia so manter, se não eu tiro
            enemy.Hurtbox.SetInvulnerable(false);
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