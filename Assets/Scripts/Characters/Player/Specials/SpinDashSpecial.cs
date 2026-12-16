using Combat;
using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    [CreateAssetMenu(fileName = "NewSpinDashSpecial", menuName = "Combat/Specials/Spin Dash Special")]
    public class SpinDashSpecial : SpecialAction {

        [field: SerializeField] public AnimationClip ChargeAnimation { get; private set; }
        [field: SerializeField] public ComboAction DashAction { get; private set; }

        [field: Header("Carga")]
        [field: SerializeField] public float MinChargeTime { get; private set; } = 0.15f;
        [field: SerializeField] public float MaxChargeTime { get; private set; } = 1f;
        [field: SerializeField] public float MinChargePower { get; private set; } = 0.4f;

        [field: Header("Controle")]
        [field: SerializeField] public float SteerSpeed { get; private set; } = 4f;
        [field: SerializeField] public float TurnBrake { get; private set; } = 60f;
        [field: SerializeField] public float TurnAcceleration { get; private set; } = 40f;
        [field: SerializeField] public float TurnSpeedKeep { get; private set; } = 0.8f;

        [field: Header("Dash")]
        [field: SerializeField] public float MinSpeed { get; private set; } = 8f;
        [field: SerializeField] public float MaxSpeed { get; private set; } = 20f;
        [field: SerializeField] public float Deceleration { get; private set; } = 15f;
        [field: SerializeField] public float EndSpeed { get; private set; } = 3f;
        
        [field: Header("Recuperação")]
        [field: SerializeField] public AnimationClip RecoveryAnimation { get; private set; }
        [field: SerializeField] public float RecoveryTime { get; private set; } = 0.3f;

        public override IState CreateState(PlayerController player){
            return new PlayerSpinDashState(player, this);
        }
    }
}