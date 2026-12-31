using UnityEngine;

namespace Characters.Shared {
    [RequireComponent(typeof(CharacterController))]
    public class CharacterMovement : MonoBehaviour {
        [Header("Basic Settings")] [SerializeField]
        private MovementStats defaultStats;

        [SerializeField] private float gravity = 30f;
        [SerializeField] private float knockbackDeceleration = 20f;
        [SerializeField] private float wallSlideSpeed = 2f;
        [SerializeField] private Vector2 wallJumpForce = new Vector2(8f, 12f);
        [SerializeField] private float groundSnapDistance = 0.5f;
        [SerializeField] private LayerMask groundLayers = ~0;

        public MovementStats Stats { get; private set; }
        public bool IsGrounded { get; private set; }
        public Vector3 WallNormal { get; private set; }
        public float VerticalVelocity => verticalVelocity;
        public bool HasKnockback => knockbackVelocity.sqrMagnitude > 0.01f;
        public bool HitWall => (collisionFlags & CollisionFlags.Sides) != 0;
        public bool IsAttached => attachedTo != null;
        public bool HasLanded => IsGrounded && verticalVelocity <= 0f;
        public float HorizontalSpeed => new Vector2(moveVelocity.x, moveVelocity.z).magnitude;
        private bool IsFrozen => hitStop != null && hitStop.IsFrozen;

        private CharacterController controller;
        private Vector2 moveInput;
        private float verticalVelocity;
        private Vector3 knockbackVelocity;
        private CollisionFlags collisionFlags;
        private Transform attachedTo;
        private bool isWallSliding;
        private float gravityScale = 1f;
        private bool hasAirDecelerationOverride;
        private float airDecelerationOverride;
        private Vector3 moveVelocity;
        private bool canCutJump;
        private bool hasRunMomentum;
        private bool isRunning;
        private HitStop hitStop;

        private void Awake(){
            controller = GetComponent<CharacterController>();
            Stats = defaultStats;
            TryGetComponent(out hitStop);
        }

        private void Update(){
            if (IsAttached || IsFrozen) {
                return;
            }

            bool wasGrounded = IsGrounded;

            if (IsGrounded && verticalVelocity < 0f) {
                verticalVelocity = -2f;
            }

            Vector3 horizontal = new Vector3(moveInput.x, 0f, moveInput.y);
            if (horizontal.sqrMagnitude > 1f) {
                horizontal.Normalize();
            }

            bool useRunSpeed = isRunning || (hasRunMomentum && !IsGrounded);
            float speed = useRunSpeed ? Stats.RunSpeed : Stats.MoveSpeed;
            Vector3 targetVelocity = new Vector3(horizontal.x, 0f, horizontal.z * Stats.DepthSpeedMultiplier) * speed;
            moveVelocity = Vector3.MoveTowards(moveVelocity, targetVelocity, MoveRate(targetVelocity) * Time.deltaTime);

            float deceleration = !IsGrounded && hasAirDecelerationOverride ? airDecelerationOverride : knockbackDeceleration;
            knockbackVelocity = Vector3.MoveTowards(knockbackVelocity, Vector3.zero, deceleration * Time.deltaTime);

            verticalVelocity -= gravity * gravityScale * Time.deltaTime;

            if (isWallSliding && verticalVelocity < -wallSlideSpeed) {
                verticalVelocity = -wallSlideSpeed;
            }

            Vector3 finalMove = moveVelocity + (Vector3.up * verticalVelocity) + knockbackVelocity;
            collisionFlags = controller.Move(finalMove * Time.deltaTime);
            IsGrounded = controller.isGrounded;
            SnapToGround(wasGrounded);

            if (HasLanded) {
                hasRunMomentum = false;
            }
        }

        private void LateUpdate(){
            if (!IsAttached) {
                return;
            }

            transform.position = attachedTo.position;
        }

        private void OnControllerColliderHit(ControllerColliderHit hit){
            if (Mathf.Abs(hit.normal.y) < 0.1f) {
                WallNormal = hit.normal;
            }
        }

        private float JumpVelocity(float height){
            return Mathf.Sqrt(2f * gravity * height);
        }

        private float MoveRate(Vector3 targetVelocity){
            if (!IsGrounded) {
                return Stats.AirAcceleration;
            }

            bool hasInput = targetVelocity.sqrMagnitude > 0.0001f;

            if (hasInput) {
                return Stats.Acceleration;
            }

            return isRunning ? Stats.RunBrakeDeceleration : Stats.Deceleration;
        }

        public void SetStats(MovementStats stats){
            Stats = stats != null ? stats : defaultStats;
        }

        public void SetAirDeceleration(float deceleration){
            airDecelerationOverride = deceleration;
            hasAirDecelerationOverride = true;
        }

        public void ResetAirDeceleration(){
            hasAirDecelerationOverride = false;
        }

        public void ScaleImpulse(float factor){
            knockbackVelocity *= factor;
        }

        public void SetGravityScale(float scale){
            gravityScale = scale;
        }

        public void SetWallSliding(bool active){
            isWallSliding = active;
        }

        public void SetVerticalVelocity(float velocity){
            verticalVelocity = velocity;
            canCutJump = false;
        }

        public void SetRunning(bool running){
            isRunning = running;
        }

        public void WallJump(Vector3 wallNormal){
            knockbackVelocity = wallNormal * wallJumpForce.x;
            verticalVelocity = wallJumpForce.y;
            canCutJump = false;
        }

        public void Move(Vector2 input){
            moveInput = input;
        }

        public void Jump(){
            verticalVelocity = JumpVelocity(Stats.JumpHeight);
            canCutJump = true;
        }

        public void AirJump(){
            verticalVelocity = JumpVelocity(Stats.AirJumpHeight);
            canCutJump = true;
        }

        public void CutJump(){
            if (!canCutJump || verticalVelocity <= 0f) {
                return;
            }

            verticalVelocity *= Stats.JumpCutMultiplier;
            canCutJump = false;
        }

        public void StopFalling(){
            if (verticalVelocity < 0f) {
                verticalVelocity = 0f;
            }

            canCutJump = false;
        }

        public void StopVertical(){
            verticalVelocity = 0f;
            canCutJump = false;
        }

        public void Stop(){
            moveInput = Vector2.zero;
            moveVelocity = Vector3.zero;
        }

        public void Freeze(){
            Stop();
            ClearImpulse();
            StopVertical();
            SetGravityScale(0f);
        }

        public void ApplyImpulse(Vector3 force){
            Vector3 horizontalForce = force;
            horizontalForce.y = 0f;
            knockbackVelocity = horizontalForce;

            if (force.y != 0f) {
                verticalVelocity = force.y;
                canCutJump = false;
            }
        }

        public void ClearImpulse(){
            knockbackVelocity = Vector3.zero;
        }

        public void AttachTo(Transform target){
            attachedTo = target;
            controller.enabled = false;
            IsGrounded = false;
        }

        public void Detach(){
            attachedTo = null;
            controller.enabled = true;
            verticalVelocity = 0f;
            knockbackVelocity = Vector3.zero;
            moveVelocity = Vector3.zero;
            canCutJump = false;
        }

        public void KeepRunMomentum(){
            hasRunMomentum = true;
        }

        private void SnapToGround(bool wasGrounded){
            if (!wasGrounded || IsGrounded || verticalVelocity > 0f) {
                return;
            }

            Vector3 origin = transform.position + Vector3.up * 0.1f;
            float maxDistance = groundSnapDistance + 0.1f;

            if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, maxDistance, groundLayers, QueryTriggerInteraction.Ignore)) {
                return;
            }

            if (Vector3.Angle(hit.normal, Vector3.up) > controller.slopeLimit) {
                return;
            }

            controller.Move(Vector3.down * hit.distance);
            IsGrounded = controller.isGrounded;
        }
    }
}