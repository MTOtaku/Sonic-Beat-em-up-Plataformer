using Characters.Shared;
using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    [CreateAssetMenu(fileName = "NewTransformationUltimate", menuName = "Combat/Ultimates/Transformation Ultimate")]
    public class TransformationUltimate : UltimateAction {

        [field: SerializeField] public AnimationClip TransformAnimation { get; private set; }
        [field: Tooltip("Warning: The animation must be in the Transformation controller")]
        [field: SerializeField] public AnimationClip RevertAnimation { get; private set; } //precisa estar no controller da versão transformada

        [field: Header("Forma")]
        [field: SerializeField] public CharacterAnimations FormAnimations { get; private set; }
        [field: SerializeField] public MoveSet FormMoveSet { get; private set; }
        
        [field: Header("Movimento")]
        [field: Tooltip("Ficha de movimento da forma (velocidade, pulos extras, voo). Vazio = mantém a do personagem.")]
        [field: SerializeField] public MovementStats FormMovementStats { get; private set; }
        
        [field: Header("Defesa")]
        [field: SerializeField] public bool HealOnTransform { get; private set; } = true;
        [field: SerializeField] public bool Invulnerable { get; private set; }
        [field: Tooltip("Damage Received Multiplier (example: 0.5 = takes 50% less dmg")]
        [field: SerializeField] public float DamageMultiplier { get; private set; } = 0.5f;

        [field: Header("Barra")]
        [field: SerializeField] public float DrainPerSecond { get; private set; } = 10f;
        [field: SerializeField] public bool MeterGainWhileTransformed { get; private set; }
        
        [field: Header("Resistência")]
        [field: SerializeField] public bool OverrideToughness { get; private set; }
        [field: SerializeField] public int FormArmor { get; private set; } = 2;
        [field: SerializeField] public int FormThrowThreshold { get; private set; } = 6;
        
        [field: Header("Efeitos")]
        [field: SerializeField] public AttackArea ShockwavePrefab { get; private set; }

        public override bool SpendsMeter => false;

        public override IState CreateState(PlayerController player){
            return new PlayerTransformState(player, this);
        }
    }
}