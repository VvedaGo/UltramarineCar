using DG.Tweening;
using Game.Car;
using UnityEngine;
using static Enums;

namespace Game
{
    public sealed class CameraLooker : MonoBehaviour
    {
        private const float Angle = 60f;
        private const float Duration = 5f;

        [SerializeField] private Vector3 _biasToLook;
        [SerializeField] private Transform cameraTransform;

        private Transform _target;
        private CarTriggerObserver _observer;
        private Tween _rotation;

        public void SetTarget(Transform target, Car.Car car)
        {
            Unbind();
            _target = target;
            _observer = car.TriggerObserver;
            _observer.SetNewDirection += SetDirectionRotate;
        }

        private void OnDestroy() => Unbind();

        private void Unbind()
        {
            _rotation?.Kill();
            if (_observer != null)
                _observer.SetNewDirection -= SetDirectionRotate;
        }

        private void LateUpdate()
        {
            if (_target == null)
                return;

            transform.position = _target.position;
            if (cameraTransform != null)
                cameraTransform.localPosition = _biasToLook;
        }

        private void SetDirectionRotate(DirectionRotate direction)
        {
            if (_target == null || direction == DirectionRotate.None)
                return;

            _rotation?.Kill();
            _rotation = transform.DORotate(new Vector3(0f, _target.eulerAngles.y + Angle * (int)direction, 0f), Duration);
        }
    }
}
