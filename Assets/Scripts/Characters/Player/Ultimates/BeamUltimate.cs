using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    [CreateAssetMenu(fileName = "NewBeamUltimate", menuName = "Combat/Ultimates/Beam Ultimate")]
    public class BeamUltimate : UltimateAction {
        [field: SerializeField] public AnimationClip StartupAnimation { get; private set; }
        [field: SerializeField] public AnimationClip FiringAnimation { get; private set; }
        [field: SerializeField] public AnimationClip RecoveryAnimation { get; private set; }

        [field: Header("Raio")]
        [field: SerializeField] public AttackArea BeamPrefab { get; private set; }

        [field: SerializeField] public Vector2 SpawnOffset { get; private set; } = new Vector2(1f, 0.8f);

        public override IState CreateState(PlayerController player){
            return new PlayerBeamUltimateState(player, this);
        }
    }
}