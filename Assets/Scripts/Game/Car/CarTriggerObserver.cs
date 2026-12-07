using System;
using Game.Road;
using UnityEngine;

namespace Game.Car
{
    public sealed class CarTriggerObserver : MonoBehaviour
    {
        public event Action Crash;
        public event Action<Enums.DirectionRotate> SetNewDirection;
        public event Action<int> OnScoreUp;
        public event Action<int> OnCoinUp;
        public event Action EnterOnCentre;

        private void OnCollisionEnter(Collision other)
        {
            if (!enabled || !other.transform.TryGetComponent(out Baricade barricade))
                return;

            HitBarricade(barricade);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!enabled)
                return;

            if (other.TryGetComponent(out Baricade barricade))
                HitBarricade(barricade);
            else if (other.TryGetComponent(out ZoneDirectionSetter direction))
                SetNewDirection?.Invoke(direction.GetRotation);
            else if (other.TryGetComponent(out ZoneScore score) && score.TryVisit())
                OnScoreUp?.Invoke(1);
            else if (other.TryGetComponent(out CentreTile centre) && centre.TryVisit())
                EnterOnCentre?.Invoke();
            else if (other.TryGetComponent(out Coin coin) && coin.TryPickUp())
                OnCoinUp?.Invoke(1);
        }

        private void HitBarricade(Baricade barricade)
        {
            if (barricade.TryHit())
                Crash?.Invoke();
        }
    }
}
