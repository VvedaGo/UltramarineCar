using System;
using StaticData;
using UnityEngine;

namespace Infrastructure.Services
{
    public sealed class SaveLoadService : ISaveLoadService
    {
        private const string ProgressKey = "PlayerProgress";
        private readonly WorldData _worldData;

        public SaveLoadService(WorldData worldData) => _worldData = worldData;

        public void Save()
        {
            PlayerPrefs.SetString(ProgressKey, JsonUtility.ToJson(_worldData));
            PlayerPrefs.Save();
        }

        public void Load()
        {
            string saved = PlayerPrefs.GetString(ProgressKey, string.Empty);
            if (string.IsNullOrWhiteSpace(saved))
                return;

            try
            {
                WorldData restored = JsonUtility.FromJson<WorldData>(saved);
                if (restored?.PlayerProgress != null)
                {
                    _worldData.PlayerProgress.MaxScore = Math.Max(0, restored.PlayerProgress.MaxScore);
                    _worldData.PlayerProgress.CountCoins = Math.Max(0, restored.PlayerProgress.CountCoins);
                }

                if (restored?.Setting != null)
                {
                    _worldData.Setting.MusicVolume = Mathf.Clamp(restored.Setting.MusicVolume, 0f, 1f);
                    _worldData.Setting.SoundVolume = Mathf.Clamp(restored.Setting.SoundVolume, 0f, 1f);
                }
            }
            catch (ArgumentException)
            {
                Debug.LogWarning("Ignoring invalid saved UltramarineCar progress.");
            }
        }
    }
}
