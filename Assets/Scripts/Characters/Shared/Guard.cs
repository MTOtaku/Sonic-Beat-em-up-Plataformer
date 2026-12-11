using Combat;
using UnityEngine;

namespace Characters.Shared {
    [RequireComponent(typeof(CharacterVisual))]
    public class Guard : MonoBehaviour {

        [SerializeField] private float parryWindow = 0.15f;
        [SerializeField] private float blockPushMultiplier = 0.3f;

        public float BlockPushMultiplier => blockPushMultiplier;
        public bool IsGuarding { get; private set; }

        private CharacterVisual visual;
        private float guardStartTime;

        private void Awake(){
            visual = GetComponent<CharacterVisual>();
        }

        public void StartGuard(){
            IsGuarding = true;
            guardStartTime = Time.time;
        }

        public void StopGuard(){
            IsGuarding = false;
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

            bool inParryWindow = Time.time - guardStartTime <= parryWindow;
            return inParryWindow ? GuardResult.Parried : GuardResult.Blocked;
        }
    }
}