using System.Collections.Generic;
using UnityEngine;

namespace Combat {
    public class Targetable : MonoBehaviour {

        private static readonly List<Targetable> all = new List<Targetable>();

        public static IReadOnlyList<Targetable> All => all;

        private void OnEnable(){
            all.Add(this);
        }

        private void OnDisable(){
            all.Remove(this);
        }
    }
}