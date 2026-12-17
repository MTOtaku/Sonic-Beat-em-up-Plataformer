using Combat;
using UnityEngine;

namespace Characters.Shared {
    public class Toughness : MonoBehaviour {
        [SerializeField] private int armor = 0;
        [SerializeField] private int throwThreshold = 4;
        [SerializeField] private float wallStunDuration = 1.5f;
        [SerializeField] private float juggleGravityScale = 0.5f;
        [SerializeField] private float parryStunDuration = 1f;

        private bool hasOverride;
        private int overrideArmor;
        private int overrideThrowThreshold;

        private int Armor => hasOverride ? overrideArmor : armor;
        private int ThrowThreshold => hasOverride ? overrideThrowThreshold : throwThreshold;

        public float ParryStunDuration => parryStunDuration;
        public float WallStunDuration => wallStunDuration;
        public float JuggleGravityScale => juggleGravityScale;


        public HitReaction Evaluate(HitData hit){
            if (hit.Power < Armor) {
                return HitReaction.Armored;
            }

            if (hit.Power >= ThrowThreshold) {
                return HitReaction.Thrown;
            }

            return HitReaction.Hurt;
        }

        public void SetOverride(int newArmor, int newThrowThreshold){
            overrideArmor = newArmor;
            overrideThrowThreshold = newThrowThreshold;
            hasOverride = true;
        }

        public void ClearOverride(){
            hasOverride = false;
        }
    }
}