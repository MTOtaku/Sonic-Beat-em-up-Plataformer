using Characters.Shared;
using UnityEngine;

namespace Combat {
    [RequireComponent(typeof(HitStop))]
    public class HitFeedback : MonoBehaviour {
        private HitStop hitStop;
        private Hitbox hitbox;
        private Hurtbox hurtbox;

        private void Awake(){
            hitStop = GetComponent<HitStop>();
            hitbox = GetComponentInChildren<Hitbox>();
            hurtbox = GetComponentInChildren<Hurtbox>();
        }

        private void OnEnable(){
            if (hitbox != null)
                hitbox.Landed += OnLanded;

            if (hurtbox != null)
                hurtbox.Hit += OnHurt;
        }

        private void OnDisable(){
            if (hitbox != null)
                hitbox.Landed -= OnLanded;

            if (hurtbox != null)
                hurtbox.Hit -= OnHurt;
        }
        
        private void OnLanded(ComboAction action){
            hitStop.Freeze(action.HitstopDuration);
        }
        
        private void OnHurt(HitData hit){
            if (hit.Guard != GuardResult.None) {
                return;
            }

            hitStop.Freeze(hit.Hitstop);
        }
    }
}