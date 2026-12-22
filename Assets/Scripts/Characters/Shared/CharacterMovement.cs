using UnityEngine;

namespace Characters.Shared {
    [RequireComponent(typeof(CharacterController))]
    public class CharacterMovement : MonoBehaviour {
        [Header("Basic Settings")] [SerializeField]
        private float moveSpeed = 10.0f;

        [SerializeField] private float jumpHeight = 1.0f;
        [SerializeField] private float gravity = 30f;
        [SerializeField] private float knockbackDeceleration = 20f;
        [SerializeField] private float wallSlideSpeed = 2f;
        [SerializeField] private Vector2 wallJumpForce = new Vector2(8f, 12f);


        public bool IsGrounded { get; private set; }
        public Vector3 WallNormal { get; private set; }
        public float VerticalVelocity => verticalVelocity;
        public bool HasKnockback => knockbackVelocity.sqrMagnitude > 0.01f;
        public bool HitWall => (collisionFlags & CollisionFlags.Sides) != 0;
        public bool IsAttached => attachedTo != null;
        public bool HasLanded => IsGrounded && verticalVelocity <= 0f;

        private CharacterController controller;
        private Vector2 moveInput;
        private float verticalVelocity;
        private Vector3 knockbackVelocity;
        private CollisionFlags collisionFlags;
        private Transform attachedTo;
        private bool isWallSliding;
        private float gravityScale = 1f;
        private float speedMultiplier = 1f;
        private float jumpMultiplier = 1f;
        private bool hasAirDecelerationOverride;
        private float airDecelerationOverride;

        private void Awake(){
            controller = GetComponent<CharacterController>();
        }
        
        private void OnControllerColliderHit(ControllerColliderHit hit){
            if (Mathf.Abs(hit.normal.y) < 0.1f) {
                WallNormal = hit.normal;
            }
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
        
        public void SetSpeedMultiplier(float multiplier){
            speedMultiplier = Mathf.Max(multiplier, 0f);
        }

        public void SetJumpMultiplier(float multiplier){
            jumpMultiplier = Mathf.Max(multiplier, 0f);
        }

        public void SetGravityScale(float scale){
            gravityScale = scale;
        }

        public void SetWallSliding(bool active){
            isWallSliding = active;
        }
        
        public void SetVerticalVelocity(float velocity){
            verticalVelocity = velocity;
        }

        public void WallJump(Vector3 wallNormal){
            knockbackVelocity = wallNormal * wallJumpForce.x;
            verticalVelocity = wallJumpForce.y;
        }

        public void Move(Vector2 input){
            moveInput = input;
        }

        public void Jump(){
            if (IsGrounded) {
                verticalVelocity = Mathf.Sqrt(2f * gravity * jumpHeight * jumpMultiplier);
            }
        }

        public void StopFalling(){
            if (verticalVelocity < 0f) {
                verticalVelocity = 0f;
            }
        }

        public void StopVertical(){
            verticalVelocity = 0f;
        }

        public void Stop(){
            moveInput = Vector2.zero;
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
            }
        }

        public void ClearImpulse(){
            float deceleration = !IsGrounded && hasAirDecelerationOverride ? airDecelerationOverride : knockbackDeceleration;
            knockbackVelocity = Vector3.MoveTowards(knockbackVelocity, Vector3.zero, deceleration * Time.deltaTime);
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
        }

        private void LateUpdate(){
            if (!IsAttached) {
                return;
            }

            transform.position = attachedTo.position;
        }

        void Update(){
            if (IsAttached) {
                return;
            }

            if (IsGrounded && verticalVelocity < 0f) {
                verticalVelocity = -2f;
            }

            Vector3 horizontal = new Vector3(moveInput.x, 0f, moveInput.y);
            if (horizontal.sqrMagnitude > 1f) {
                horizontal.Normalize();
            }

            knockbackVelocity =
                Vector3.MoveTowards(knockbackVelocity, Vector3.zero, knockbackDeceleration * Time.deltaTime);

            verticalVelocity -= gravity * gravityScale * Time.deltaTime;

            if (isWallSliding && verticalVelocity < -wallSlideSpeed) {
                verticalVelocity = -wallSlideSpeed;
            }

            Vector3 finalMove = (horizontal * moveSpeed * speedMultiplier) + (Vector3.up * verticalVelocity) +
                                (knockbackVelocity);
            collisionFlags = controller.Move(finalMove * Time.deltaTime);
            IsGrounded = controller.isGrounded;
        }
    }
}