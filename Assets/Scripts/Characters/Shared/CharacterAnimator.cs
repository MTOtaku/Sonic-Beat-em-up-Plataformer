using UnityEngine;

namespace Characters.Shared {
    public class CharacterAnimator : MonoBehaviour {

        [SerializeField] private Animator animator;

        public void Play(string animationName){
            int hash = Animator.StringToHash(animationName);

            if (!animator.HasState(0, hash)) {
                Debug.LogWarning($"{name} não tem o estado '{animationName}' no Animator", this);
                return;
            }

            animator.Play(hash, 0, 0f);
        }
    }
}