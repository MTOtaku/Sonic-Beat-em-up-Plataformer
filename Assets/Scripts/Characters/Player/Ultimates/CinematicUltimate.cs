using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    [CreateAssetMenu(fileName = "NewCinematicUltimate", menuName = "Combat/Ultimates/Cinematic Ultimate")]
    public class CinematicUltimate : UltimateAction {

        [field: SerializeField] public ComboAction StartupAction { get; private set; }
        
        [field: SerializeField] public CinematicSequence CinematicPrefab { get; private set; }
        [field: SerializeField] public bool InvulnerableStartup { get; private set; } = true;

        public override IState CreateState(PlayerController player){
            return new PlayerCinematicUltimateState(player, this);
        }
    }
}