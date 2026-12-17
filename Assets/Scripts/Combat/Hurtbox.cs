using System;
using Characters.Shared;
using UnityEngine;

namespace Combat {
    public class Hurtbox : MonoBehaviour {
        private Health health;
        private Guard guard;
        public event Action<HitData> Hit;
        public bool IsInvulnerable => stateInvulnerable || formInvulnerable;
        private bool stateInvulnerable;
        private bool formInvulnerable;
        
        private void Awake(){
            health = GetComponentInParent<Health>();
            guard = GetComponentInParent<Guard>();

            if (health == null) {
                Debug.LogWarning($"{name} tem Hurtbox mas sem Health nele ou nos pais", this);
            }
        }

        public GuardResult TakeHit(HitData hit){
            hit.Guard = guard != null ? guard.Evaluate(hit) : GuardResult.None;

            Hit?.Invoke(hit);

            if (hit.Guard != GuardResult.None || hit.GrabPoint != null) {
                return hit.Guard;
            }

            health?.TakeDamage(hit.Damage);
            return hit.Guard;
        }
        
        public void SetInvulnerable(bool value){
            stateInvulnerable = value;
        }

        public void SetFormInvulnerable(bool value){
            formInvulnerable = value;
        }
    }
}