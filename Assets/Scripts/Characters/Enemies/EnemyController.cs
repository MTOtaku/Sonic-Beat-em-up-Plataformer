using Characters.Shared;
using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Enemies {
    [RequireComponent(typeof(CharacterMovement))]
    [RequireComponent(typeof(CharacterVisual))]
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(CharacterAnimator))]
    [RequireComponent(typeof(Toughness))]
    public class EnemyController : MonoBehaviour {
        public CharacterMovement Movement { get; private set; }
        public CharacterVisual Visual { get; private set; }
        public Hitbox Hitbox { get; private set; }
        public Hurtbox Hurtbox { get; private set; }
        public Health Health { get; private set; }
        public CharacterAnimator CharacterAnimator { get; private set; }
        public Toughness Toughness { get; private set; }
        
        public StateMachine StateMachine { get; private set; }
        public EnemyIdleState IdleState { get; private set; }
        public EnemyStunnedState StunnedState { get; private set; }
        //public EnemyWalkState WalkState { get; private set; } // deixarei comentado para poder compilar na unity e deixar pronto pra quando fazer
        //public EnemyAirState AirState { get; private set; }
        //public EnemyAttackState AttackState { get; private set; }
        public EnemyHurtState HurtState { get; private set; }
        public EnemyThrownState ThrownState { get; private set; }
        public EnemyGrabbedState GrabbedState { get; private set; }
        public EnemyJuggleState JuggleState { get; private set; }

        //[SerializeField] private ComboAction[] groundCombo; //mesma coisa, provavelmente devo usar mais a frente

        //public ComboAction[] GroundCombo => groundCombo; // lembrar de trocar os nomes quando fazer o inimigo bater

        private void Awake(){
            Movement = GetComponent<CharacterMovement>();
            Visual = GetComponent<CharacterVisual>();
            Health = GetComponent<Health>();
            Hitbox = GetComponentInChildren<Hitbox>();
            Hurtbox = GetComponentInChildren<Hurtbox>();
            CharacterAnimator = GetComponent<CharacterAnimator>();
            Toughness = GetComponent<Toughness>();

            StateMachine = new StateMachine();
            IdleState = new EnemyIdleState(this);
            HurtState = new EnemyHurtState(this);
            StunnedState = new EnemyStunnedState(this);
            ThrownState = new EnemyThrownState(this);
            GrabbedState = new EnemyGrabbedState(this);
            JuggleState = new EnemyJuggleState(this);
            //WalkState = new EnemyWalkState(this);
            //AirState = new EnemyAirState(this);
            //AttackState = new EnemyAttackState(this);
        }

        private void Start(){
            StateMachine.ChangeState(IdleState);
        }

        private void Update(){
            StateMachine.Tick();
        }

        private void OnEnable(){
            Hurtbox.Hit += OnHit;
            Health.Died += OnDied;
        }

        private void OnDisable(){
            Hurtbox.Hit -= OnHit;
            Health.Died -= OnDied;
        }

        private void OnHit(HitData hit){
            if (hit.GrabPoint != null) {
                GrabbedState.SetHit(hit);
                StateMachine.ChangeState(GrabbedState);
                return;
            }

            switch (Toughness.Evaluate(hit)) {
                case HitReaction.Armored:
                    return;

                case HitReaction.Hurt:
                    bool alreadyAirborne = !Movement.IsGrounded;
                    bool launched = hit.IsLauncher && hit.Knockback.y > 0f;

                    if (alreadyAirborne || launched) {
                        JuggleState.SetHit(hit);
                        StateMachine.ChangeState(JuggleState);
                    }
                    else {
                        hit.Knockback.y = 0f;
                        HurtState.SetHit(hit);
                        StateMachine.ChangeState(HurtState);
                    }
                    break;

                case HitReaction.Thrown:
                    ThrownState.SetHit(hit);
                    StateMachine.ChangeState(ThrownState);
                    break;
            }
        }

        private void OnDied(){
            gameObject.SetActive(false); // temporário: depois vira um estado de morte
        }
    }
}