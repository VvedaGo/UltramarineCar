using Infrastructure.Services;
using StaticData;
using UnityEngine;
using UnityEngine.UI;

namespace Ui
{
    public sealed class Setting : MonoBehaviour
    {
        [SerializeField] private Slider _musicSlider;
        [SerializeField] private Slider _soundsSlider;

        private SettingData _data;
        private ISaveLoadService _save;

        public void LoadSetting(SettingData data, ISaveLoadService save)
        {
            _data = data;
            _save = save;
            _musicSlider.SetValueWithoutNotify(_data.MusicVolume);
            _soundsSlider.SetValueWithoutNotify(_data.SoundVolume);
        }

        public void OpenMenu() => gameObject.SetActive(true);

        public void ValueChanged()
        {
            if (_data == null)
                return;

            _data.MusicVolume = _musicSlider.value;
            _data.SoundVolume = _soundsSlider.value;
            _save.Save();
        }

        public void CloseMenu()
        {
            ValueChanged();
            gameObject.SetActive(false);
        }
    }
}
