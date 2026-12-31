using UnityEngine;

namespace Characters.Shared {
    [RequireComponent(typeof(CharacterAnimator))]
    public class HitStop : MonoBehaviour {
        [Tooltip("Trava de segurança: nenhuma pausa passa disso, mesmo com valor errado na ficha.")]
        [SerializeField] private float maxDuration = 0.25f;

        private CharacterAnimator characterAnimator;
        private float remaining;

        public bool IsFrozen => remaining > 0f;

        private void Awake(){
            characterAnimator = GetComponent<CharacterAnimator>();
        }

        private void Update(){
            if (!IsFrozen) {
                return;
            }

            remaining -= Time.deltaTime;

            if (remaining <= 0f) {
                remaining = 0f;
                characterAnimator.SetPaused(false);
            }
        }

        public void Freeze(float duration){
            if (duration <= 0f) {
                return;
            }

            remaining = Mathf.Max(remaining, Mathf.Min(duration, maxDuration));
            characterAnimator.SetPaused(true);
        }
    }
}