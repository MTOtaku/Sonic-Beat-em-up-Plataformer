using System;
using UnityEngine;

namespace Combat {
    public class GrabPoint : MonoBehaviour {

        public event Action Released;

        public void Release(){
            Released?.Invoke();
        }
    }
}