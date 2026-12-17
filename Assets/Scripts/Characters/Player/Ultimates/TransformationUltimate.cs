using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    [CreateAssetMenu(fileName = "NewTransformationUltimate", menuName = "Combat/Ultimates/Transformation Ultimate")]
    public class TransformationUltimate : UltimateAction {

        [field: SerializeField] public AnimationClip TransformAnimation { get; private set; }

        [field: Header("Forma")]
        [field: SerializeField] public RuntimeAnimatorController FormAnimations { get; private set; }
        [field: SerializeField] public MoveSet FormMoveSet { get; private set; }

        [field: Header("Defesa")]
        [field: SerializeField] public bool HealOnTransform { get; private set; } = true;
        [field: SerializeField] public bool Invulnerable { get; private set; }
        [field: SerializeField] public float DamageMultiplier { get; private set; } = 0.5f;

        [field: Header("Barra")]
        [field: SerializeField] public float DrainPerSecond { get; private set; } = 10f;
        [field: SerializeField] public bool MeterGainWhileTransformed { get; private set; }

        public override bool SpendsMeter => false;

        public override IState CreateState(PlayerController player){
            return new PlayerTransformState(player, this);
        }
    }
}