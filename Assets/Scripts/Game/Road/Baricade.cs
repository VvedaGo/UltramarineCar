using UnityEngine;

namespace Game.Road
{
    [RequireComponent(typeof(Collider))]
    public sealed class Baricade : MonoBehaviour
    {
        private Collider _collider;
        private bool _consumed;

        private void Awake()
        {
            _collider = GetComponent<Collider>();
            _collider.isTrigger = true;
        }

        public bool TryHit()
        {
            if (_consumed)
                return false;

            _consumed = true;
            _collider.enabled = false;
            return true;
        }
    }
}
