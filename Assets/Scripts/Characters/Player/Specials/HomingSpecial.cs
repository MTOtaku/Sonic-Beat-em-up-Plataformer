using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    [CreateAssetMenu(fileName = "NewHomingSpecial", menuName = "Combat/Specials/Homing Special")]
    public class HomingSpecial : SpecialAction {
        [field: SerializeField] public ComboAction HitAction { get; private set; }
        [field: SerializeField] public float Speed { get; private set; } = 20f;
        [field: SerializeField] public float MaxDuration { get; private set; } = 0.5f;

        [field: Header("Bounce")]
        [field: SerializeField]
        public AnimationClip BounceAnimation { get; private set; }

        [field: SerializeField] public float BounceRecovery { get; private set; } = 0.25f;
        [field: SerializeField] public Vector2 BounceImpulse { get; private set; } = new Vector2(0f, 10f);
        [field: SerializeField] public Vector2 NoTargetDirection { get; private set; } = new Vector2(1f, -1f);
        [field: SerializeField] public float TargetHeightOffset { get; private set; } = 0.5f;

        public override IState CreateState(PlayerController player){
            return new PlayerHomingState(player, this);
        }
    }
}