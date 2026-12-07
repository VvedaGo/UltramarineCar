using Game.Car;
using Infrastructure.GameStateMachine;
using Infrastructure.Services;
using StaticData;
using TMPro;
using UnityEngine;

namespace Ui
{
    public sealed class GameHud : MonoBehaviour
    {
        [SerializeField] private LosePanel _losePanel;
        [SerializeField] private RelivePanel _relivePanel;
        [SerializeField] private TextMeshProUGUI _coinCount;
        [SerializeField] private TextMeshProUGUI _scoreCount;

        private PlayerProgress _progress;
        private ISaveLoadService _save;
        private Car _car;
        private int _runCoins;
        private int _score;
        private bool _usedRelive;

        public void Initialize(GameStateMachine stateMachine, SceneLoader sceneLoader, WorldData worldData, Car car, ISaveLoadService save)
        {
            _progress = worldData.PlayerProgress;
            _save = save;
            _car = car;
            _losePanel.Initialize(sceneLoader, stateMachine);
            _relivePanel.Close();
            _losePanel.Close();
            DisplayCoins();
            UpdateScore(0);
            _car.ScoreChanged += UpdateScore;
            _car.CoinsChanged += UpdateCoins;
            _car.Lose += HandleCrash;
        }

        private void OnDestroy()
        {
            if (_car == null)
                return;

            _car.ScoreChanged -= UpdateScore;
            _car.CoinsChanged -= UpdateCoins;
            _car.Lose -= HandleCrash;
        }

        private void UpdateCoins(int total)
        {
            _progress.AddCoins(total - _runCoins);
            _runCoins = total;
            _save.Save();
            DisplayCoins();
        }

        private void DisplayCoins() => _coinCount.text = $"Coins : {_progress.CountCoins}";

        private void UpdateScore(int score)
        {
            _score = score;
            _scoreCount.text = $"Score : {score}";
        }

        private void HandleCrash()
        {
            _progress.RecordScore(_score);
            _save.Save();

            if (!_usedRelive && _progress.CountCoins >= RelivePanel.CoinCost)
                _relivePanel.Open();
            else
                ShowResult();
        }

        public bool TryRelive()
        {
            if (_usedRelive || !_progress.TrySpendCoins(RelivePanel.CoinCost))
                return false;

            if (!_car.Relive())
            {
                _progress.AddCoins(RelivePanel.CoinCost);
                return false;
            }

            _usedRelive = true;
            _save.Save();
            DisplayCoins();
            return true;
        }

        public void ShowResult()
        {
            _scoreCount.text = $"Score : {_score} | Best : {_progress.MaxScore}";
            _losePanel.Open();
        }
    }
}
