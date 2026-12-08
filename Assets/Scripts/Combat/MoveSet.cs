using UnityEngine;

namespace Combat {
    [CreateAssetMenu(fileName = "NewMoveSet", menuName = "Combat/Move Set")]
    public class MoveSet : ScriptableObject {

        [field: SerializeField] public ComboAction[] GroundCombo { get; private set; }

        [field: Header("Finalizadores (substituem o último golpe)")]
        [field: SerializeField] public ComboAction UpFinisher { get; private set; }
        [field: SerializeField] public ComboAction SideFinisher { get; private set; }
        [field: SerializeField] public ComboAction DownFinisher { get; private set; }
    }
}