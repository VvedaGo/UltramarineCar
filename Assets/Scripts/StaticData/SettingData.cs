using System;

namespace StaticData
{
    [Serializable]
    public class SettingData
    {
        public float MusicVolume;
        public float SoundVolume;

        public SettingData()
        {
            MusicVolume = 1f;
            SoundVolume = 1f;
        }
    }
}