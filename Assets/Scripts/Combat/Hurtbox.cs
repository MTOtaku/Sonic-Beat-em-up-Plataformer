using System;
using Characters.Shared;
using UnityEngine;

namespace Combat {
    public class Hurtbox : MonoBehaviour {
        private Health health;

        public event Action<HitData> Hit;

        private void Awake(){
            health = GetComponentInParent<Health>();
            if (health == null) {
                Debug.LogWarning($"{name} tem Hurtbox mas sem Health nele ou nos pais", this);
            }
        }

        public void TakeHit(HitData hit){
            Hit?.Invoke(hit);

            if (hit.GrabPoint != null) {
                return;
            }

            health?.TakeDamage(hit.Damage);
        }
    }
}