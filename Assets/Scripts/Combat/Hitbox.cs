using System;
using System.Collections.Generic;
using UnityEngine;

namespace Combat {
    [RequireComponent(typeof(BoxCollider))]
    public class Hitbox : MonoBehaviour {
        [SerializeField] private GrabPoint grabPoint;
        [SerializeField] private bool logHits;
        [SerializeField] private LayerMask targetLayers;
        [SerializeField] private bool radialKnockback;
        public bool HasHit => hitAnyone;
        public event Action Parried;
        public event Action<ComboAction> Landed;

        private BoxCollider box;
        private readonly HashSet<Hurtbox> alreadyHit = new HashSet<Hurtbox>();
        private bool isActive;
        private ComboAction currentAction;

        private bool hitAnyone;

        private float power = 1f;

        private void Awake(){
            box = GetComponent<BoxCollider>();
            box.isTrigger = true;
        }

        private void FixedUpdate(){
            if (!isActive) {
                return;
            }

            Vector3 center = box.transform.TransformPoint(box.center);
            Vector3 halfExtents = Vector3.Scale(box.size, box.transform.lossyScale) * 0.5f;

            Collider[] hits = Physics.OverlapBox(center, halfExtents, box.transform.rotation, targetLayers);

            foreach (Collider other in hits) {
                if (!other.TryGetComponent(out Hurtbox hurtbox)) {
                    continue;
                }

                if (hurtbox.IsInvulnerable) {
                    continue;
                }

                if (!alreadyHit.Add(hurtbox)) {
                    continue;
                }

                Vector3 forward = box.transform.right;

                if (radialKnockback) {
                    Vector3 away = hurtbox.transform.position - box.transform.position;
                    away.y = 0f;

                    if (away.sqrMagnitude > 0.001f)
                        forward = away.normalized;
                }

                HitData hit = new HitData {
                    Damage = currentAction.Damage,
                    Hitstun = currentAction.HitstunDuration * power,
                    Knockback = (forward * currentAction.Knockback.x + Vector3.up * currentAction.Knockback.y) * power,
                    Power = currentAction.KnockbackPower,
                    GrabPoint = currentAction.IsGrab ? grabPoint : null,
                    IsLauncher = currentAction.IsLauncher,
                    Hitstop = currentAction.HitstopDuration,
                };

                GuardResult result = hurtbox.TakeHit(hit);

                if (result == GuardResult.Parried) {
                    Deactivate();
                    Parried?.Invoke();
                    return;
                }

                if (result == GuardResult.None) {
                    hitAnyone = true;
                    Landed?.Invoke(currentAction);
                }

                if (logHits) {
                    Debug.Log($"[{Time.frameCount}] {currentAction.name} acertou {hurtbox.name} ({hit.Damage} de dano)",
                        this);
                }

                if (currentAction.IsGrab) {
                    Deactivate();
                    return;
                }
            }
        }

        private void OnDrawGizmos(){
            if (!isActive || box == null) {
                return;
            }

            Gizmos.color = new Color(1f, 0f, 0f, 0.4f);
            Gizmos.matrix = box.transform.localToWorldMatrix;
            Gizmos.DrawCube(box.center, box.size);
        }

        public void Prepare(ComboAction action, float power = 1f){
            currentAction = action;
            this.power = power;
            alreadyHit.Clear();
            isActive = false;
            hitAnyone = false;
        }

        public void Activate(){
            // Evita um bug de agarrar 2 inimigos durante um ataque de grab que tenha continuação (como air dive grab e ground drag)
            if (currentAction != null && currentAction.IsGrab && hitAnyone) {
                return;
            }

            alreadyHit.Clear();
            isActive = true;
        }

        public void Deactivate(){
            isActive = false;
        }
    }
}