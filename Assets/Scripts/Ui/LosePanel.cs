using Infrastructure.GameStateMachine;
using Infrastructure.Services;
using UnityEngine;

namespace Ui
{
    public sealed class LosePanel : MonoBehaviour
    {
        private SceneLoader _sceneLoader;
        private GameStateMachine _stateMachine;

        public void Initialize(SceneLoader sceneLoader, GameStateMachine stateMachine)
        {
            _sceneLoader = sceneLoader;
            _stateMachine = stateMachine;
        }

        public void Open() => gameObject.SetActive(true);
        public void Close() => gameObject.SetActive(false);
        public void RestartGame() => _sceneLoader.Load("GameScene", _stateMachine.Enter<GameLoadInfoState>, reload: true);
        public void MainMenu() => _sceneLoader.Load("MenuScene", _stateMachine.Enter<LoadInfoState>);
    }
}
