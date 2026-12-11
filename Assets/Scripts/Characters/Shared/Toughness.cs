using Combat;
using UnityEngine;

namespace Characters.Shared {
    public class Toughness : MonoBehaviour {
        [SerializeField] private int armor = 0;
        [SerializeField] private int throwThreshold = 4;
        [SerializeField] private float wallStunDuration = 1.5f;
        [SerializeField] private float juggleGravityScale = 0.5f;
        [SerializeField] private float parryStunDuration = 1f;
        public float ParryStunDuration => parryStunDuration;
        public float WallStunDuration => wallStunDuration;
        public float JuggleGravityScale => juggleGravityScale;

        public HitReaction Evaluate(HitData hit){
            if (hit.Power < armor) {
                return HitReaction.Armored;
            }

            if (hit.Power >= throwThreshold) {
                return HitReaction.Thrown;
            }

            return HitReaction.Hurt;
        }
    }
}