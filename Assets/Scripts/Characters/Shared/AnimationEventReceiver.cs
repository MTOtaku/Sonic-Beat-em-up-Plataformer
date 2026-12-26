using System;
using Combat;
using UnityEngine;

namespace Characters.Shared {
    public class AnimationEventReceiver : MonoBehaviour {
        [SerializeField] private Hitbox hitbox;
        [SerializeField] private GrabPoint grabPoint;
        public event Action DashRequested;

        public void Dash(){
            DashRequested?.Invoke();
        }

        public void HitboxOn(){
            hitbox.Activate();
        }

        public void HitboxOff(){
            hitbox.Deactivate();
        }

        public void GrabRelease(){
            grabPoint.Release();
        }
    }
}