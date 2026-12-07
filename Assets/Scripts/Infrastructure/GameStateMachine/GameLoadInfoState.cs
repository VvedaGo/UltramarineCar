using Game;
using Game.Car;
using Infrastructure.Services;
using StaticData;
using Ui;
using UnityEngine;

namespace Infrastructure.GameStateMachine
{
    public class GameLoadInfoState : IGameState
    {
        private readonly GameStateMachine _gameStateMachine;
        private readonly GameFactory _gameFactory;
        private readonly UiGameFactory _uiGameFactory;
        private readonly WorldData _worldData;
        private readonly SceneLoader _sceneLoader;
        private readonly ISaveLoadService _save;

        public GameLoadInfoState(GameStateMachine gameStateMachine, GameFactory gameFactory,
            UiGameFactory uiGameFactory, WorldData worldData, SceneLoader sceneLoader, ISaveLoadService save)
        {
            _gameStateMachine = gameStateMachine;
            _gameFactory = gameFactory;
            _uiGameFactory = uiGameFactory;
            _worldData = worldData;
            _sceneLoader = sceneLoader;
            _save = save;
        }

        public void Enter()
        {
            Car car = _gameFactory.SpawnCar();

            GameHud gameHud = _uiGameFactory.CreateGameHud();
            gameHud.Initialize(_gameStateMachine, _sceneLoader, _worldData, car, _save);
            
            WayBuilder wayBuilder=new WayBuilder(_gameFactory,car);
            wayBuilder.SpawnStartTile();
            wayBuilder.SpawnFirstTiles();
            car.Initialize(wayBuilder);
            Camera camera = Camera.main;
            if (camera != null)
                camera.GetComponentInParent<CameraLooker>()?.SetTarget(car.transform, car);
            _gameStateMachine.Enter<GameLoopState>();
            
        }

        public void Exit()
        {
        }
    }
}