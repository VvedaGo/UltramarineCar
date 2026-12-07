using Infrastructure.Services;
using UnityEngine;
using static Enums;

namespace Game.Car
{
    public sealed class CarRotator : MonoBehaviour
    {
        private const float CornerAngle = 90f;

        [SerializeField] private CarTriggerObserver _carTriggerObserver;
        [SerializeField, Min(0.01f)] private float _speedRotate = 6f;

        private InputSystem _inputSystem;
        private bool _turning;
        private Quaternion _goal;
        private DirectionRotate _direction;
        private DirectionRotate _queuedDirection;
        private Vector3 _checkpointPosition;
        private Quaternion _checkpointRotation;
        private DirectionRotate _checkpointDirection;

        private void OnEnable()
        {
            if (_inputSystem == null)
                _inputSystem = FindObjectOfType<InputSystem>();
            if (_inputSystem != null)
                _inputSystem.MouseDown += StartRotate;

            _carTriggerObserver.SetNewDirection += SetDirectionRotate;
        }

        private void OnDisable()
        {
            if (_inputSystem != null)
                _inputSystem.MouseDown -= StartRotate;
            _carTriggerObserver.SetNewDirection -= SetDirectionRotate;
        }

        public void SaveCheckpoint()
        {
            if (_turning)
                return;

            _checkpointPosition = transform.position;
            _checkpointRotation = transform.rotation;
            _checkpointDirection = _direction;
        }

        public void RestoreCheckpoint()
        {
            transform.SetPositionAndRotation(_checkpointPosition, _checkpointRotation);
            _direction = _checkpointDirection;
            _queuedDirection = DirectionRotate.None;
            _turning = false;
            Physics.SyncTransforms();
        }

        private void StartRotate()
        {
            if (_turning || _direction == DirectionRotate.None)
                return;

            SaveCheckpoint();
            _goal = transform.rotation * Quaternion.Euler(0f, CornerAngle * (int)_direction, 0f);
            _turning = true;
        }

        private void SetDirectionRotate(DirectionRotate direction)
        {
            if (direction == DirectionRotate.None)
                return;

            if (_turning || _direction != DirectionRotate.None)
                _queuedDirection = direction;
            else
                _direction = direction;
        }

        private void FixedUpdate()
        {
            if (!_turning)
                return;

            transform.rotation = Quaternion.RotateTowards(transform.rotation, _goal, _speedRotate);
            if (Quaternion.Angle(transform.rotation, _goal) > 0.01f)
                return;

            transform.rotation = _goal;
            _turning = false;
            _direction = _queuedDirection;
            _queuedDirection = DirectionRotate.None;
        }
    }
}
