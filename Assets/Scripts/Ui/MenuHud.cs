using Infrastructure.GameStateMachine;
using Infrastructure.Services;
using StaticData;
using TMPro;
using UnityEngine;

namespace Ui
{
    public sealed class MenuHud : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _bestScore;
        [SerializeField] private TextMeshProUGUI _coinsCount;

        private SceneLoader _sceneLoader;
        private GameStateMachine _stateMachine;

        public void Initialize(SceneLoader sceneLoader, GameStateMachine stateMachine, WorldData data, ISaveLoadService save)
        {
            _sceneLoader = sceneLoader;
            _stateMachine = stateMachine;
            _bestScore.text = $"Best Score : {data.PlayerProgress.MaxScore}";
            _coinsCount.text = $"Coins : {data.PlayerProgress.CountCoins}";
            GetComponentInChildren<Setting>(true)?.LoadSetting(data.Setting, save);
        }

        public void Play() => _sceneLoader.Load("GameScene", _stateMachine.Enter<GameLoadInfoState>);
    }
}
