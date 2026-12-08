using Combat;
using UnityEngine;

namespace Characters.Shared {
    public class AnimationEventReceiver : MonoBehaviour {

        [SerializeField] private Hitbox hitbox;

        public void HitboxOn(){
            hitbox.Activate();
        }

        public void HitboxOff(){
            hitbox.Deactivate();
        }
    }
}