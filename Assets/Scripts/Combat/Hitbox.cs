using System.Collections.Generic;
using UnityEngine;

namespace Combat {
    [RequireComponent(typeof(BoxCollider))]
    public class Hitbox : MonoBehaviour {
        [SerializeField] private GrabPoint grabPoint;
        
        private BoxCollider box;
        private readonly HashSet<Hurtbox> alreadyHit = new HashSet<Hurtbox>();
        private bool isActive;
        private ComboAction currentAction;

        private void Awake(){
            box = GetComponent<BoxCollider>();
            box.isTrigger = true;
        }

        public void Prepare(ComboAction action){
            currentAction = action;
            alreadyHit.Clear();
            isActive = false;
        }

        public void Activate(){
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

            foreach (Collider other in hits) {
                if (!other.TryGetComponent(out Hurtbox hurtbox)) {
                    continue;
                }

                if (!alreadyHit.Add(hurtbox)) {
                    continue;
                }

                HitData hit = new HitData {
                    Damage = currentAction.Damage,
                    Hitstun = currentAction.HitstunDuration,
                    Knockback = box.transform.right * currentAction.Knockback.x + Vector3.up * currentAction.Knockback.y,
                    Power = currentAction.KnockbackPower,
                    GrabPoint = currentAction.IsGrab ? grabPoint : null,
                };
                hurtbox.TakeHit(hit);
                if (currentAction.IsGrab) {
                    Deactivate();
                    return;
                }
            }
        }
    }
}