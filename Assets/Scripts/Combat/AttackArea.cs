using System;
using UnityEngine;

namespace Combat {
    [RequireComponent(typeof(Hitbox))]
    public class AttackArea : MonoBehaviour {
        [SerializeField] private ComboAction action;
        [SerializeField] private float tickInterval = 0.15f;
        [SerializeField] private float lifetime = 3f;

        private Hitbox hitbox;
        private float tickTimer;
        private float lifeTimer;
        private bool isRunning;

        public event Action Finished;
        
        public float Elapsed => lifeTimer;
        public float Lifetime => lifetime;

        private void Awake(){
            hitbox = GetComponent<Hitbox>();
        }

        public void Begin(){
            tickTimer = 0f;
            lifeTimer = 0f;
            isRunning = true;

            hitbox.Prepare(action);
            hitbox.Activate();
        }

        private void Update(){
            if (!isRunning) {
                return;
            }

            lifeTimer += Time.deltaTime;

            if (lifeTimer >= lifetime) {
                End();
                return;
            }

            tickTimer += Time.deltaTime;

            if (tickTimer >= tickInterval) {
                tickTimer -= tickInterval;
                hitbox.Activate();
            }
        }

        private void End(){
            isRunning = false;
            hitbox.Deactivate();
            Finished?.Invoke();
            Destroy(gameObject);
        }
    }
}