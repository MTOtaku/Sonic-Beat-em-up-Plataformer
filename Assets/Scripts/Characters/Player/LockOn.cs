using System.Collections.Generic;
using Combat;
using UnityEngine;

namespace Characters.Player {
    public class LockOn : MonoBehaviour {

        [SerializeField] private float range = 10f;

        public Targetable CurrentTarget { get; private set; }
        public bool IsLocked => CurrentTarget != null;

        private readonly List<Targetable> candidates = new List<Targetable>();

        private void Update(){
            if (IsLocked && (!CurrentTarget.isActiveAndEnabled || !InRange(CurrentTarget))) {
                Release();
            }
        }

        public void Toggle(){
            if (IsLocked) {
                Release();
                return;
            }

            CurrentTarget = FindNearest();
        }

        public void Release(){
            CurrentTarget = null;
        }

        public void CycleNext(){
            if (!IsLocked) {
                return;
            }

            BuildSortedCandidates();

            if (candidates.Count <= 1) {
                return;
            }

            int index = candidates.IndexOf(CurrentTarget);
            CurrentTarget = candidates[(index + 1) % candidates.Count];
        }

        public Targetable GetBestTarget(){
            return IsLocked ? CurrentTarget : FindNearest();
        }

        private Targetable FindNearest(){
            BuildSortedCandidates();
            return candidates.Count > 0 ? candidates[0] : null;
        }

        private void BuildSortedCandidates(){
            candidates.Clear();

            foreach (Targetable target in Targetable.All) {
                if (InRange(target)) {
                    candidates.Add(target);
                }
            }

            candidates.Sort((a, b) => DistanceSqr(a).CompareTo(DistanceSqr(b)));
        }

        private bool InRange(Targetable target){
            return DistanceSqr(target) <= range * range;
        }

        private float DistanceSqr(Targetable target){
            return (target.transform.position - transform.position).sqrMagnitude;
        }
    }
}