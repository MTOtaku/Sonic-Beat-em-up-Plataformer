using UnityEngine;

namespace Combat {
    public struct HitData {
        public int Damage;
        public float Hitstun;
        public float Hitstop;
        public Vector3 Knockback;
        public int Power;
        public GrabPoint GrabPoint;
        public bool IsLauncher;
        public GuardResult Guard;
    }
}