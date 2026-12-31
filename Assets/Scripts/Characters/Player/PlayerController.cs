using UnityEngine;
using Characters.Shared;
using Combat;
using Core.FSM;

namespace Characters.Player {
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(Toughness))]
    [RequireComponent(typeof(CharacterMovement))]
    [RequireComponent(typeof(PlayerInputReader))]
    [RequireComponent(typeof(CharacterVisual))]
    [RequireComponent(typeof(CharacterAnimator))]
    [RequireComponent(typeof(Guard))]
    [RequireComponent(typeof(LockOn))]
    [RequireComponent(typeof(UltimateMeter))]
    [RequireComponent(typeof(FormHandler))]
    [RequireComponent(typeof(AirActions))]
    [RequireComponent(typeof(HitStop))]
    public class PlayerController : MonoBehaviour {
        [SerializeField] private MoveSet moveSet;
        public CharacterMovement Movement { get; private set; }
        public PlayerInputReader Reader { get; private set; }
        public CharacterVisual Visual { get; private set; }
        public Hitbox Hitbox { get; private set; }
        public CharacterAnimator CharacterAnimator { get; private set; }
        public GrabPoint GrabPoint { get; private set; }
        public Hurtbox Hurtbox { get; private set; }
        public Health Health { get; private set; }
        public Toughness Toughness { get; private set; }
        public PlayerHurtState HurtState { get; private set; }
        public Guard Guard { get; private set; }
        public LockOn LockOn { get; private set; }
        public UltimateMeter UltimateMeter { get; private set; }
        public AnimationEventReceiver AnimationEvents { get; private set; }
        public FormHandler FormHandler { get; private set; }
        public AirActions AirActions { get; private set; }
        public HitStop HitStop { get; private set; }


        public StateMachine StateMachine { get; private set; }
        public PlayerIdleState IdleState { get; private set; }
        public PlayerWalkState WalkState { get; private set; }
        public PlayerAirState AirState { get; private set; }
        public PlayerFlyState FlyState { get; private set; }
        public PlayerAttackState AttackState { get; private set; }
        public PlayerAirAttackState AirAttackState { get; private set; }
        public PlayerAirDodgeState AirDodgeState { get; private set; }
        public PlayerWallSlideState WallSlideState { get; private set; }
        public PlayerWallJumpState WallJumpState { get; private set; }
        public PlayerBlockState BlockState { get; private set; }
        public PlayerParryState ParryState { get; private set; }
        public PlayerQuickStepState QuickStepState { get; private set; }
        public PlayerDashAttackState DashAttackState { get; private set; }
        public PlayerRunState RunState { get; private set; }
        public MoveSet MoveSet => formMoveSet != null ? formMoveSet : moveSet;

        public bool IsPushingWall {
            get {
                Vector2 input = Reader.MoveInput;
                Vector3 inputDirection = new Vector3(input.x, 0f, input.y);
                return Vector3.Dot(inputDirection, Movement.WallNormal) < -0.5f;
            }
        }

        public CharacterAnimations Animations => CharacterAnimator.Animations;
        private MoveSet formMoveSet;


        private void Awake(){
            Movement = GetComponent<CharacterMovement>();
            Reader = GetComponent<PlayerInputReader>();
            Visual = GetComponent<CharacterVisual>();
            Hitbox = GetComponentInChildren<Hitbox>();
            CharacterAnimator = GetComponent<CharacterAnimator>();
            GrabPoint = GetComponentInChildren<GrabPoint>();
            Hurtbox = GetComponentInChildren<Hurtbox>();
            Health = GetComponent<Health>();
            Toughness = GetComponent<Toughness>();
            Guard = GetComponent<Guard>();
            LockOn = GetComponent<LockOn>();
            UltimateMeter = GetComponent<UltimateMeter>();
            AnimationEvents = GetComponentInChildren<AnimationEventReceiver>();
            FormHandler = GetComponent<FormHandler>();
            AirActions = GetComponent<AirActions>();
            HitStop = GetComponent<HitStop>();

            StateMachine = new StateMachine();
            IdleState = new PlayerIdleState(this);
            WalkState = new PlayerWalkState(this);
            AirState = new PlayerAirState(this);
            FlyState = new PlayerFlyState(this);
            AttackState = new PlayerAttackState(this);
            AirAttackState = new PlayerAirAttackState(this);
            AirDodgeState = new PlayerAirDodgeState(this);
            WallSlideState = new PlayerWallSlideState(this);
            WallJumpState = new PlayerWallJumpState(this);
            HurtState = new PlayerHurtState(this);
            BlockState = new PlayerBlockState(this);
            ParryState = new PlayerParryState(this);
            QuickStepState = new PlayerQuickStepState(this);
            RunState = new PlayerRunState(this);
            DashAttackState = new PlayerDashAttackState(this);
        }

        private void OnEnable(){
            Hurtbox.Hit += OnHit;
            Health.Died += OnDied;
            Hitbox.Landed += OnHitLanded;
        }

        private void Start(){
            StateMachine.ChangeState(IdleState);
        }

        private void Update(){
            Reader.ReadInput(HitStop.IsFrozen);

            if (Reader.LockOnPressed) {
                LockOn.Toggle();
            }

            if (Reader.NextTargetPressed) {
                LockOn.CycleNext();
            }

            if (Movement.IsGrounded) {
                AirActions.Restore();
            }

            if (HitStop.IsFrozen) {
                return;
            }

            StateMachine.Tick();
        }

        private void OnDisable(){
            Hurtbox.Hit -= OnHit;
            Health.Died -= OnDied;
            Hitbox.Landed -= OnHitLanded;
        }

        public void SetFormMoveSet(MoveSet value){
            formMoveSet = value;
        }

        public void ReturnToNeutral(){
            if (!Movement.IsGrounded) {
                StateMachine.ChangeState(AirState);
                return;
            }

            StateMachine.ChangeState(Reader.MoveInput != Vector2.zero ? WalkState : IdleState);
        }

        public bool TryAirJump(){
            if (!Reader.JumpPressed || !AirActions.HasJump) {
                return false;
            }

            Reader.ConsumeJumpBuffer();
            AirActions.ConsumeJump();
            Movement.AirJump();
            return true;
        }

        public bool TryStartSpecial(){
            bool airborne = !Movement.IsGrounded;
            SpecialSet set = airborne ? MoveSet.AirSpecials : MoveSet.GroundSpecials;

            Vector2 input = Reader.MoveInput;
            AttackDirection direction = AttackInput.ReadDirection(input, Visual.FacingDirection);
            SpecialAction special = set.Choose(direction);

            if (special == null) {
                return false;
            }

            if (airborne && !AirActions.TryUseSpecial(special)) {
                return false;
            }

            if (direction == AttackDirection.Forward || direction == AttackDirection.Back) {
                Visual.FaceDirection(input.x);
            }

            StateMachine.ChangeState(special.CreateState(this));
            return true;
        }

        public bool TryStartUltimate(){
            if (!Reader.UltimatePressed) {
                return false;
            }

            UltimateAction ultimate = MoveSet.Ultimate;

            if (ultimate == null || FormHandler.IsTransformed) {
                return false;
            }

            if (ultimate.SpendsMeter) {
                if (!UltimateMeter.TrySpendUltimate())
                    return false;
            }
            else if (!UltimateMeter.CanUseUltimate) {
                return false;
            }

            StateMachine.ChangeState(ultimate.CreateState(this));
            return true;
        }

        public bool TryStartRevert(){
            if (!FormHandler.IsRevertPending) {
                return false;
            }

            StateMachine.ChangeState(new PlayerRevertState(this, FormHandler.ActiveForm));
            return true;
        }

        public bool TryStartGroundAction(){
            if (TryStartRevert()) {
                return true;
            }

            if (Reader.BlockPressed) {
                StateMachine.ChangeState(BlockState);
                return true;
            }

            if (TryStartUltimate()) {
                return true;
            }

            if (Reader.SpecialPressed && TryStartSpecial()) {
                return true;
            }

            if (Reader.AttackPressed) {
                StateMachine.ChangeState(AttackState);
                return true;
            }

            if (Reader.DoubleTapDirection != Vector2.zero && QuickStepState.IsReady) {
                QuickStepState.SetDirection(Reader.DoubleTapDirection);
                StateMachine.ChangeState(QuickStepState);
                return true;
            }

            if (Reader.JumpBuffered) {
                Reader.ConsumeJumpBuffer();
                AirActions.ConsumeCoyote();
                Movement.Jump();
                StateMachine.ChangeState(AirState);
                return true;
            }

            return false;
        }

        public bool TryStartAirAction(){
            if (TryStartUltimate()) {
                return true;
            }

            if (Reader.SpecialPressed && TryStartSpecial()) {
                return true;
            }

            if (Reader.AttackPressed && AirActions.CanAttack && MoveSet.Air.Length > 0) {
                StateMachine.ChangeState(AirAttackState);
                return true;
            }

            if (Reader.BlockPressed) {
                if (MoveSet.CanAirDodge) {
                    if (AirActions.HasDodge)
                        StateMachine.ChangeState(AirDodgeState);

                    return true;
                }

                StateMachine.ChangeState(BlockState);
                return true;
            }

            return false;
        }

        public bool TryStartFlight(){
            if (!Reader.JumpPressed || !Movement.Stats.CanFly || !AirActions.HasFlightTime) {
                return false;
            }

            Reader.ConsumeJumpBuffer();
            StateMachine.ChangeState(FlyState);
            return true;
        }

        public bool TryCoyoteJump(){
            if (!Reader.JumpBuffered || !AirActions.HasCoyote) {
                return false;
            }

            Reader.ConsumeJumpBuffer();
            AirActions.ConsumeCoyote();
            Movement.Jump();
            return true;
        }

        public void UpdateFacing(Vector2 input){
            if (LockOn.IsLocked) {
                Visual.FaceTarget(LockOn.CurrentTarget.transform.position);
                return;
            }

            Visual.FaceDirection(input.x);
        }

        private void OnHit(HitData hit){
            if (hit.Guard == GuardResult.Blocked) {
                BlockState.OnBlocked(hit);
                return;
            }

            if (hit.Guard == GuardResult.Parried) {
                StateMachine.ChangeState(ParryState);
                return;
            }

            if (Toughness.Evaluate(hit) == HitReaction.Armored) {
                return;
            }

            HurtState.SetHit(hit);
            StateMachine.ChangeState(HurtState);
        }

        public void ApplySelfImpulse(Vector2 impulse){
            Vector3 worldImpulse = Vector3.right * (Visual.FacingDirection * impulse.x)
                                   + Vector3.up * impulse.y;
            Movement.ApplyImpulse(worldImpulse);
        }

        private void OnHitLanded(ComboAction action){
            UltimateMeter.Add(action.MeterGain);
        }

        public void EndAttack(){
            Hitbox.Deactivate();
            GrabPoint.Drop();
            Movement.SetGravityScale(1f);
        }

        private void OnDied(){
            Debug.Log("Game Over");
            gameObject.SetActive(false); // temporário: depois vira um estado de derrota
        }
    }
}