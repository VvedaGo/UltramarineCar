using UnityEngine;

namespace Game.Car
{
    public sealed class CarMover : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float moveSpeed = 2f;

        private void FixedUpdate() =>
            transform.position += transform.forward * (moveSpeed * Time.fixedDeltaTime);
    }
}
