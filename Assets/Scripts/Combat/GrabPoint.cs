using System;
using UnityEngine;

namespace Combat {
    public class GrabPoint : MonoBehaviour {

        public event Action Released;
        public event Action Dropped;
        
        public event Action<GrabPoint> HandedOff;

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