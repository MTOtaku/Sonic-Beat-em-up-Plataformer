using System;
using UnityEngine;

namespace Characters.Player {
    [RequireComponent(typeof(PlayerController))]
    public class FormHandler : MonoBehaviour {
        private PlayerController player;

        public TransformationUltimate ActiveForm { get; private set; }
        public bool IsRevertPending { get; private set; }
        public bool IsTransformed => ActiveForm != null;

        public event Action<TransformationUltimate> FormChanged;

        private void Awake(){
            player = GetComponent<PlayerController>();
        }

        private void Update(){
            if (!IsTransformed || IsRevertPending) {
                return;
            }

            player.UltimateMeter.Drain(ActiveForm.DrainPerSecond * Time.deltaTime);

            if (player.UltimateMeter.IsEmpty)
                IsRevertPending = true;
        }

        public void Apply(TransformationUltimate form){
            ActiveForm = form;
            IsRevertPending = false;
            
            if (form.OverrideToughness)
                player.Toughness.SetOverride(form.FormArmor, form.FormThrowThreshold);

            player.CharacterAnimator.SetController(form.FormAnimations);
            player.SetFormMoveSet(form.FormMoveSet);
            player.Movement.SetSpeedMultiplier(form.SpeedMultiplier);
            player.Movement.SetJumpMultiplier(form.JumpMultiplier);
            player.Health.SetDamageMultiplier(form.DamageMultiplier);
            player.Hurtbox.SetFormInvulnerable(form.Invulnerable);
            player.UltimateMeter.SetCanGain(form.MeterGainWhileTransformed);

            if (form.HealOnTransform)
                player.Health.HealFull();

            FormChanged?.Invoke(form);
        }

        public void Revert(){
            IsRevertPending = false;
            if (!IsTransformed) {
                return;
            }
            
            ActiveForm = null;

            player.CharacterAnimator.SetController(null);
            player.SetFormMoveSet(null);
            player.Movement.SetSpeedMultiplier(1f);
            player.Movement.SetJumpMultiplier(1f);
            player.Health.SetDamageMultiplier(1f);
            player.Hurtbox.SetFormInvulnerable(false);
            player.UltimateMeter.SetCanGain(true);
            player.Toughness.ClearOverride();
            
            FormChanged?.Invoke(null);
        }
    }
}