using System;
using UnityEngine;

namespace Characters.Player {
    [RequireComponent(typeof(PlayerController))]
    public class FormHandler : MonoBehaviour {
        private PlayerController player;

        public TransformationUltimate ActiveForm { get; private set; }
        public bool IsTransformed => ActiveForm != null;

        public event Action<TransformationUltimate> FormChanged;

        private void Awake(){
            player = GetComponent<PlayerController>();
        }

        private void Update(){
            if (!IsTransformed) {
                return;
            }

            player.UltimateMeter.Drain(ActiveForm.DrainPerSecond * Time.deltaTime);

            if (player.UltimateMeter.IsEmpty)
                Revert();
        }

        public void Apply(TransformationUltimate form){
            ActiveForm = form;

            player.CharacterAnimator.SetController(form.FormAnimations);
            player.SetFormMoveSet(form.FormMoveSet);
            player.Health.SetDamageMultiplier(form.DamageMultiplier);
            player.Hurtbox.SetFormInvulnerable(form.Invulnerable);
            player.UltimateMeter.SetCanGain(form.MeterGainWhileTransformed);

            if (form.HealOnTransform)
                player.Health.HealFull();

            FormChanged?.Invoke(form);
        }

        public void Revert(){
            if (!IsTransformed) {
                return;
            }

            ActiveForm = null;

            player.CharacterAnimator.SetController(null);
            player.SetFormMoveSet(null);
            player.Health.SetDamageMultiplier(1f);
            player.Hurtbox.SetFormInvulnerable(false);
            player.UltimateMeter.SetCanGain(true);

            FormChanged?.Invoke(null);
        }
    }
}