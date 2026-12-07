using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Infrastructure.Services
{
    public sealed class SceneLoader : IService
    {
        private readonly ICoroutineRunner _coroutineRunner;
        private bool _loading;

        public SceneLoader(ICoroutineRunner coroutineRunner) => _coroutineRunner = coroutineRunner;

        public void Load(string name, Action onLoaded = null, bool reload = false)
        {
            if (_loading)
                return;

            if (!reload && SceneManager.GetActiveScene().name == name)
            {
                onLoaded?.Invoke();
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(name))
            {
                Debug.LogError($"Scene '{name}' is not in Build Settings.");
                return;
            }

            _loading = true;
            _coroutineRunner.StartCoroutine(LoadScene(name, onLoaded));
        }

        private IEnumerator LoadScene(string name, Action onLoaded)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(name);
            if (operation != null)
                yield return operation;

            _loading = false;
            if (operation != null)
                onLoaded?.Invoke();
        }
    }
}
