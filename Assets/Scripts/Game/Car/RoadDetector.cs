using System;
using System.Collections.Generic;
using Game.Road;
using UnityEngine;

namespace Game.Car
{
    public sealed class RoadDetector : MonoBehaviour
    {
        private readonly HashSet<Collider> _contacts = new HashSet<Collider>();
        private bool _hadContact;

        public event Action FromRoad;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent<ZoneDirectionSetter>(out _))
                return;

            _contacts.Add(other);
            _hadContact = true;
        }

        private void OnTriggerExit(Collider other) => _contacts.Remove(other);

        private void FixedUpdate()
        {
            if (!_hadContact)
                return;

            _contacts.RemoveWhere(contact => contact == null || !contact.enabled);
            if (_contacts.Count != 0)
                return;

            _hadContact = false;
            FromRoad?.Invoke();
        }

        public void ResetContact()
        {
            _contacts.Clear();
            _hadContact = false;
        }
    }
}
