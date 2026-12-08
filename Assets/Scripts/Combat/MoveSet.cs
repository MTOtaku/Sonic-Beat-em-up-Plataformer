using UnityEngine;
using UnityEngine.Serialization;

namespace Combat {
    [CreateAssetMenu(fileName = "NewMoveSet", menuName = "Combat/Move Set")]
    public class MoveSet : ScriptableObject {

        [field: SerializeField] public ComboAction[] GroundCombo { get; private set; }

        [field: Header("Finalizadores (substituem o último golpe)")]
        [field: SerializeField] public ComboAction UpFinisher { get; private set; }
        
        [field: FormerlySerializedAs("<SideFinisher>k__BackingField")]
        [field: SerializeField] public ComboAction ForwardFinisher { get; private set; }
        [field: SerializeField] public ComboAction BackFinisher { get; private set; }
        [field: SerializeField] public ComboAction DownFinisher { get; private set; }
    }
}