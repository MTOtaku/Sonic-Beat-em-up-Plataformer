using Characters.Shared;
using UnityEngine;

namespace Combat {
    public class Hurtbox : MonoBehaviour {
        
        private Health health;
        
        private void Awake(){
            health = GetComponentInParent<Health>();
        }

        public void TakeHit(int damage){
            health.TakeDamage(damage);
        }
    }
}