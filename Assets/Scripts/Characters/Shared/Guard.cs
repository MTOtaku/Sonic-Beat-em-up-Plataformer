using Combat;
using UnityEngine;

namespace Characters.Shared {
    [RequireComponent(typeof(CharacterVisual))]
    public class Guard : MonoBehaviour {
        [SerializeField] private float parryWindow = 0.15f;
        [SerializeField] private float blockPushMultiplier = 0.3f;
        [SerializeField] private float guardCooldown = 0.25f;

        private CharacterVisual visual;
        private float guardStartTime;
        private bool parryAvailable;
        private float nextGuardTime;

        public bool CanGuard => Time.time >= nextGuardTime;
        public float BlockPushMultiplier => blockPushMultiplier;
        public bool IsGuarding { get; private set; }

                
        private void Awake(){
            visual = GetComponent<CharacterVisual>();
        }
       

        public void StartGuard(){
            parryAvailable = CanGuard;
            IsGuarding = true;
            guardStartTime = Time.time;
        }

        public void StopGuard(){
            IsGuarding = false;
            nextGuardTime = Time.time + guardCooldown;
        }

        public GuardResult Evaluate(HitData hit){
            
            if (!IsGuarding) {
                return GuardResult.None;
            }

            if (hit.GrabPoint != null) {
                return GuardResult.None;
            }

            bool fromFront = hit.Knockback.x * visual.FacingDirection <= 0f;

            if (!fromFront) {
                return GuardResult.None;
            }

            bool inParryWindow = parryAvailable && Time.time - guardStartTime <= parryWindow;
            return inParryWindow ? GuardResult.Parried : GuardResult.Blocked;
        }
    }
}