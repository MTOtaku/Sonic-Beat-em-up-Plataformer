using System.Collections.Generic;
using UnityEngine;

namespace Combat {
    [RequireComponent(typeof(Collider))]
    public class Hitbox : MonoBehaviour {
        
        private Collider hitboxCollider;
        private readonly HashSet<Hurtbox> alreadyHit = new HashSet<Hurtbox>();
        private int currentDamage;

        private void Awake(){
            hitboxCollider = GetComponent<Collider>();
            hitboxCollider.isTrigger = true;
            hitboxCollider.enabled = false;
        }

        public void Activate(int damage){
            currentDamage = damage;
            alreadyHit.Clear();
            hitboxCollider.enabled = true;
        }

        public void Deactivate(){
            hitboxCollider.enabled = false;
        }

        private void OnTriggerEnter(Collider other){
            if (!other.TryGetComponent(out Hurtbox hurtbox)) {
                return;
            }

            if (!alreadyHit.Add(hurtbox)) {
                return;
            }

            hurtbox.TakeHit(currentDamage);
        }
    }
}