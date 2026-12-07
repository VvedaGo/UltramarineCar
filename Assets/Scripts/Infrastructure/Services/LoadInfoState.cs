using Game;
using Infrastructure.GameStateMachine;
using StaticData;
using Ui;

namespace Infrastructure.Services
{
    public class LoadInfoState : IGameState
    {
        private readonly GameStateMachine.GameStateMachine _gameStateMachine;
        private readonly SceneLoader _sceneLoader;
        private readonly UiGameFactory _uiGameFactory;
        private readonly WorldData _worldData;
        private readonly ISaveLoadService _save;

        public LoadInfoState(GameStateMachine.GameStateMachine gameStateMachine,SceneLoader sceneLoader,UiGameFactory uiGameFactory,WorldData worldData, ISaveLoadService save)
        {
            _gameStateMachine = gameStateMachine;
            _sceneLoader = sceneLoader;
            _uiGameFactory = uiGameFactory;
            _worldData = worldData;
            _save = save;
        }

        public void Enter()
        {
          MenuHud hud=  _uiGameFactory.CreateMenuHud();
          hud.Initialize(_sceneLoader,_gameStateMachine,_worldData,_save);
        }

        public void Exit()
        {
        
        }

    }
}