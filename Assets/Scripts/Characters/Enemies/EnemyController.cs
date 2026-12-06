using Characters.Player;
using Characters.Shared;
using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Enemies {
    [RequireComponent(typeof(CharacterMovement))]
    [RequireComponent(typeof(CharacterVisual))]
    [RequireComponent(typeof(Health))]
    public class EnemyController : MonoBehaviour {
        public CharacterMovement Movement { get; private set; }
        public CharacterVisual Visual { get; private set; }
        public Hitbox Hitbox { get; private set; }
        public Health Health { get; private set; }
        
        public StateMachine StateMachine { get; private set; }
        public EnemyIdleState IdleState { get; private set; }
        //public EnemyWalkState WalkState { get; private set; } // deixarei comentado para poder compilar na unity e deixar pronto pra quando fazer
        //public EnemyAirState AirState { get; private set; }
        //public EnemyAttackState AttackState { get; private set; }
        public EnemyHurtState  HurtState { get; private set; }
        
        //[SerializeField] private ComboAction[] groundCombo; //mesma coisa, provavelmente devo usar mais a frente
        
        //public ComboAction[] GroundCombo => groundCombo;
        
        private void Awake(){
            Movement = GetComponent<CharacterMovement>();
            Visual = GetComponent<CharacterVisual>();
            Health = GetComponentInChildren<Health>();
            Hitbox = GetComponentInChildren<Hitbox>();
            
            StateMachine = new StateMachine();
            IdleState = new EnemyIdleState(this);
            HurtState = new EnemyHurtState(this);
            //WalkState = new PlayerWalkState(this);
            //AirState = new PlayerAirState(this);
            //AttackState = new PlayerAttackState(this);
        }

        private void Start(){
            StateMachine.ChangeState(IdleState);
        }
        
        private void Update(){
            StateMachine.Tick();
        }
        
        private void OnEnable(){
            Health.Damaged += OnDamaged;
            Health.Died += OnDied;
        }

        private void OnDisable(){
            Health.Damaged -= OnDamaged;
            Health.Died -= OnDied;
        }

        private void OnDamaged(int amount){
            StateMachine.ChangeState(HurtState);
        }

        private void OnDied(){
            gameObject.SetActive(false); // temporário: depois vira um estado de morte
        }
    }
}