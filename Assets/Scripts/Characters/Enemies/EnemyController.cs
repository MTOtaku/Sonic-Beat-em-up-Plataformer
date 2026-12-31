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
    [RequireComponent(typeof(HitStop))]
    public class EnemyController : MonoBehaviour {
        [Header("AI")] [SerializeField] private float detectionRange = 8f;
        [SerializeField] private float attackRangeX = 1.2f;
        [SerializeField] private float laneTolerance = 0.3f;
        [SerializeField] private float repositionMargin = 0.5f;
        [SerializeField] private MoveSet moveSet;
        [SerializeField] private float attackCooldown = 1.5f;

        public Transform Target { get; private set; }
        public CharacterMovement Movement { get; private set; }
        public CharacterVisual Visual { get; private set; }
        public Hitbox Hitbox { get; private set; }
        public Hurtbox Hurtbox { get; private set; }
        public Health Health { get; private set; }
        public CharacterAnimator CharacterAnimator { get; private set; }
        public Toughness Toughness { get; private set; }
        public HitStop HitStop { get; private set; }

        public StateMachine StateMachine { get; private set; }
        public EnemyIdleState IdleState { get; private set; }

        public EnemyStunnedState StunnedState { get; private set; }

        //public EnemyWalkState WalkState { get; private set; } // deixarei comentado para poder compilar na unity e deixar pronto pra quando fazer
        //public EnemyAirState AirState { get; private set; }
        public EnemyAttackState AttackState { get; private set; }
        public EnemyHurtState HurtState { get; private set; }
        public EnemyGrabbedState GrabbedState { get; private set; }
        public EnemyChaseState ChaseState { get; private set; }
        public EnemyLaunchState LaunchState { get; private set; } // Substitui o Juggle e o Thrown
        public EnemyKnockdownState KnockdownState { get; private set; } // Estado apos ser arremessado e atingir o chão

        public Vector3 ToTarget => Target.position - transform.position;
        public bool CanSeeTarget => Target != null && ToTarget.sqrMagnitude <= detectionRange * detectionRange;

        public bool IsInAttackPosition =>
            Mathf.Abs(ToTarget.x) <= attackRangeX && Mathf.Abs(ToTarget.z) <= laneTolerance;

        public float AttackRangeX => attackRangeX;

        public bool IsFarFromAttackPosition => Mathf.Abs(ToTarget.x) > attackRangeX + repositionMargin ||
                                               Mathf.Abs(ToTarget.z) > laneTolerance + repositionMargin;

        public MoveSet MoveSet => moveSet;
        public bool CanAttack => Time.time >= nextAttackTime;

        public CharacterAnimations Animations => CharacterAnimator.Animations;

        private float nextAttackTime;

        private void Awake(){
            Movement = GetComponent<CharacterMovement>();
            Visual = GetComponent<CharacterVisual>();
            Health = GetComponent<Health>();
            Hitbox = GetComponentInChildren<Hitbox>();
            Hurtbox = GetComponentInChildren<Hurtbox>();
            CharacterAnimator = GetComponent<CharacterAnimator>();
            Toughness = GetComponent<Toughness>();
            HitStop = GetComponent<HitStop>();

            StateMachine = new StateMachine();
            IdleState = new EnemyIdleState(this);
            HurtState = new EnemyHurtState(this);
            StunnedState = new EnemyStunnedState(this);
            GrabbedState = new EnemyGrabbedState(this);
            ChaseState = new EnemyChaseState(this);
            //WalkState = new EnemyWalkState(this);
            //AirState = new EnemyAirState(this);
            AttackState = new EnemyAttackState(this);
            LaunchState = new EnemyLaunchState(this);
            KnockdownState = new EnemyKnockdownState(this);
        }

        private void OnEnable(){
            Hurtbox.Hit += OnHit;
            Health.Died += OnDied;
            if (Hitbox != null) {
                Hitbox.Parried += OnParried;
            }
        }

        private void Start(){
            GameObject player = GameObject.FindWithTag("Player");

            if (player != null) {
                Target = player.transform;
            }

            StateMachine.ChangeState(IdleState);
        }

        private void Update(){
            if (HitStop.IsFrozen) {
                return;
            }

            StateMachine.Tick();
        }

        private void OnDisable(){
            Hurtbox.Hit -= OnHit;
            Health.Died -= OnDied;
            if (Hitbox != null) {
                Hitbox.Parried -= OnParried;
            }
        }

        public void StartAttackCooldown(){
            nextAttackTime = Time.time + attackCooldown;
        }

        private void OnParried(){
            StunnedState.SetDuration(Toughness.ParryStunDuration);
            StateMachine.ChangeState(StunnedState);
        }

        private void React(EnemyHitReactionState state, HitData hit){
            state.SetHit(hit);
            StateMachine.ChangeState(state);
        }

        private void OnHit(HitData hit){
            if (hit.GrabPoint != null) {
                React(GrabbedState, hit);
                return;
            }

            switch (Toughness.Evaluate(hit)) {
                case HitReaction.Armored:
                    return;

                case HitReaction.Hurt:
                    bool alreadyAirborne = !Movement.IsGrounded;
                    bool launched = hit.IsLauncher && hit.Knockback.y > 0f;

                    if (alreadyAirborne || launched) {
                        LaunchState.SetThrown(false);
                        React(LaunchState, hit);
                    }
                    else {
                        hit.Knockback.y = 0f;
                        React(HurtState, hit);
                    }

                    break;

                case HitReaction.Thrown:
                    LaunchState.SetThrown(true);
                    React(LaunchState, hit);
                    break;
            }
        }

        private void OnDied(){
            gameObject.SetActive(false); // temporário: depois vira um estado de morte
        }
    }
}