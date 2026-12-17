using UnityEngine;

namespace Characters.Shared {
    public class CharacterAnimator : MonoBehaviour {

        [SerializeField] private Animator animator;
        
        private RuntimeAnimatorController defaultController;
        private string currentAnimation;
        
        private void Awake(){
            defaultController = animator.runtimeAnimatorController;
        }
        
        public void Play(string animationName){
            int hash = Animator.StringToHash(animationName);

            if (!animator.HasState(0, hash)) {
                Debug.LogWarning($"{name} não tem o estado '{animationName}' no Animator", this);
                return;
            }

            currentAnimation = animationName;
            animator.Play(hash, 0, 0f);
        }
        
        public void SetController(RuntimeAnimatorController controller){
            float time = animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
            animator.runtimeAnimatorController = controller != null ? controller : defaultController;

            if (currentAnimation != null && animator.HasState(0, Animator.StringToHash(currentAnimation)))
                animator.Play(currentAnimation, 0, time);
        }
    }
}