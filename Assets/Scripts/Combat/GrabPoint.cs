using System;
using UnityEngine;

namespace Combat {
    public class GrabPoint : MonoBehaviour {

        public event Action Released;
        public event Action Dropped;
        
        public event Action<GrabPoint> HandedOff;
        public event Action<string> AnimationRequested;

        public void RequestAnimation(string stateName){ // Isso aqui é usado para Fazer Animações na Ultimate serem unicas (como o inimigo bater no jogador e ele revidar etc)
            AnimationRequested?.Invoke(stateName);
        }
        
        public void HandOff(GrabPoint newPoint){
            HandedOff?.Invoke(newPoint);
        }
        
        public void Release(){
            Released?.Invoke();
        }

        public void Drop(){
            Dropped?.Invoke();
        }
    }
}