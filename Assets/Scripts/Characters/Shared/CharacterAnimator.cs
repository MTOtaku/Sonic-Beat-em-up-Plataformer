using UnityEngine;

namespace Characters.Shared {
    public class CharacterAnimator : MonoBehaviour {

        [SerializeField] private Animator animator;

        public void Play(string animationName){
            animator.Play(animationName, 0, 0f);
        }
    }
}