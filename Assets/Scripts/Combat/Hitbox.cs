using System.Collections.Generic;
using UnityEngine;

namespace Combat {
    [RequireComponent(typeof(BoxCollider))]
    public class Hitbox : MonoBehaviour {

        private BoxCollider box;
        private readonly HashSet<Hurtbox> alreadyHit = new HashSet<Hurtbox>();
        private int currentDamage;
        private bool isActive;

        private void Awake(){
            box = GetComponent<BoxCollider>();
            box.isTrigger = true;
        }

        public void Activate(int damage){
            currentDamage = damage;
            alreadyHit.Clear();
            isActive = true;
        }

        public void Deactivate(){
            isActive = false;
        }

        private void FixedUpdate(){
            if (!isActive) {
                return;
            }

            Vector3 center = box.transform.TransformPoint(box.center);
            Vector3 halfExtents = Vector3.Scale(box.size, box.transform.lossyScale) * 0.5f;

            Collider[] hits = Physics.OverlapBox(center, halfExtents, box.transform.rotation);

            foreach (Collider hit in hits) {
                if (!hit.TryGetComponent(out Hurtbox hurtbox)) {
                    continue;
                }

                if (!alreadyHit.Add(hurtbox)) {
                    continue;
                }

                hurtbox.TakeHit(currentDamage);
            }
        }
    }
}