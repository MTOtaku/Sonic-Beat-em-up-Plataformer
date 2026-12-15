using System;
using UnityEngine;

namespace Combat {
    public class CinematicSequence : MonoBehaviour {
        [field: SerializeField] public GrabPoint GrabPoint { get; private set; }
        [field: SerializeField] public float MaxDuration { get; private set; } = 10f;

        public event Action Finished;

        // Animation Event: no golpe final
        public void GrabRelease(){
            GrabPoint.Release();
        }

        // Animation Event: no último frame
        public void Finish(){
            Finished?.Invoke();
        }
        
        // Animation Event: escreva o nome do estado do inimigo no campo "String"
        public void GrabbedAnimation(string stateName){
            GrabPoint.RequestAnimation(stateName);
        }
    }
}