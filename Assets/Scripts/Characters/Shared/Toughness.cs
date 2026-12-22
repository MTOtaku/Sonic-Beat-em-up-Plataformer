using Combat;
using UnityEngine;

namespace Characters.Shared {
    public class Toughness : MonoBehaviour {
        [SerializeField] private int armor = 0;
        [SerializeField] private int throwThreshold = 4;
        [SerializeField] private float wallStunDuration = 1.5f;
        [SerializeField] private float parryStunDuration = 1f;

        [Header("Ar")] [SerializeField] private float airGravityScale = 1f;
        [SerializeField] private float hangTime = 0.15f;
        [SerializeField] private float hangGravityScale = 0.2f;
        [SerializeField] private float hangDecay = 0.7f;

        [Header("Chão")] [SerializeField] private float minKnockdownTime = 0.6f;

        private bool hasOverride;
        private int overrideArmor;
        private int overrideThrowThreshold;

        private int Armor => hasOverride ? overrideArmor : armor;
        private int ThrowThreshold => hasOverride ? overrideThrowThreshold : throwThreshold;

        public float ParryStunDuration => parryStunDuration;
        public float WallStunDuration => wallStunDuration;
        public float AirGravityScale => airGravityScale;
        public float HangTime => hangTime;
        public float HangGravityScale => hangGravityScale;
        public float HangDecay => hangDecay;
        public float MinKnockdownTime => minKnockdownTime;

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