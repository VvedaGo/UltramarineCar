using System;
using UnityEngine;

namespace Game.Car
{
    public sealed class Car : MonoBehaviour
    {
        [SerializeField] private CarTriggerObserver _triggerObserver;
        [SerializeField] private RoadDetector _roadDetector;
        [SerializeField] private CarMover _carMover;
        [SerializeField] private CarRotator _carRotator;

        private WayBuilder _builder;
        private int _score;
        private int _coinsCount;
        private bool _crashed;

        public event Action<int> ScoreChanged;
        public event Action<int> CoinsChanged;
        public event Action Lose;
        public CarTriggerObserver TriggerObserver => _triggerObserver;

        public void Initialize(WayBuilder builder)
        {
            if (_builder != null)
                return;

            _builder = builder;
            _carRotator.SaveCheckpoint();
            _triggerObserver.Crash += Crash;
            _triggerObserver.OnScoreUp += AddScore;
            _triggerObserver.OnCoinUp += AddCoin;
            _triggerObserver.EnterOnCentre += EndTile;
            _roadDetector.FromRoad += Crash;
        }

        private void OnDestroy()
        {
            _triggerObserver.Crash -= Crash;
            _triggerObserver.OnScoreUp -= AddScore;
            _triggerObserver.OnCoinUp -= AddCoin;
            _triggerObserver.EnterOnCentre -= EndTile;
            _roadDetector.FromRoad -= Crash;
        }

        private void EndTile()
        {
            if (_crashed)
                return;

            _carRotator.SaveCheckpoint();
            _builder.EndTile();
        }

        private void Crash()
        {
            if (_crashed)
                return;

            _crashed = true;
            _triggerObserver.enabled = false;
            _carMover.enabled = false;
            _carRotator.enabled = false;
            Lose?.Invoke();
        }

        public bool Relive()
        {
            if (!_crashed)
                return false;

            _carRotator.RestoreCheckpoint();
            _roadDetector.ResetContact();
            _crashed = false;
            _triggerObserver.enabled = true;
            _carRotator.enabled = true;
            _carMover.enabled = true;
            return true;
        }

        private void AddScore(int score)
        {
            if (!_crashed)
                ScoreChanged?.Invoke(_score += score);
        }

        private void AddCoin(int count)
        {
            if (!_crashed)
                CoinsChanged?.Invoke(_coinsCount += count);
        }
    }
}
