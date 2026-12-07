using DG.Tweening;
using UnityEngine;

namespace Game
{
    public sealed class Coin : MonoBehaviour
    {
        private const float SpinDuration = 5f;
        private const float PickupDuration = 0.7f;
        private const float PickupRise = 13f;

        private Tween _animation;
        private bool _pickedUp;

        private void OnEnable()
        {
            if (_pickedUp)
                return;

            _animation = transform.DORotate(new Vector3(0f, 360f, 0f), SpinDuration, RotateMode.LocalAxisAdd)
                .SetEase(Ease.Linear).SetLoops(-1);
        }

        private void OnDisable() => _animation?.Kill();

        public bool TryPickUp()
        {
            if (_pickedUp)
                return false;

            _pickedUp = true;
            _animation?.Kill();
            _animation = transform.DOMoveY(transform.position.y + PickupRise, PickupDuration)
                .SetEase(Ease.Linear).OnComplete(() => Destroy(gameObject));
            return true;
        }
    }
}
