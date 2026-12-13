using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    [CreateAssetMenu(fileName = "NewMeleeSpecial", menuName = "Combat/Specials/Melee Special")]
    public class MeleeSpecial : SpecialAction {

        [field: SerializeField] public ComboAction Action { get; private set; }

        public override IState CreateState(PlayerController player){
            return new PlayerMeleeSpecialState(player, Action);
        }
    }
}