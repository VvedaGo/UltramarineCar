using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ui
{
    public sealed class RelivePanel : MonoBehaviour
    {
        public const int CoinCost = 100;
        private const float TimeToRelive = 10f;

        [SerializeField] private Image _fillAmountTime;
        [SerializeField] private TextMeshProUGUI _timeLeftText;
        [SerializeField] private GameHud _gameHud;

        private float _remaining;

        public void Open()
        {
            _remaining = TimeToRelive;
            gameObject.SetActive(true);
            RefreshCountdown();

            foreach (Button button in GetComponentsInChildren<Button>(true))
            {
                for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
                {
                    if (button.onClick.GetPersistentTarget(i) == this &&
                        button.onClick.GetPersistentMethodName(i) == nameof(WatchAdd))
                        button.gameObject.SetActive(false);
                }
            }
        }

        public void Close() => gameObject.SetActive(false);

        // Legacy prefab callback retained; no ad provider is installed.
        public void WatchAdd() { }

        public void PayCoin()
        {
            if (_remaining > 0f && _gameHud.TryRelive())
                Close();
        }

        private void Update()
        {
            _remaining = Mathf.Max(0f, _remaining - Time.unscaledDeltaTime);
            RefreshCountdown();

            if (_remaining <= 0f)
            {
                Close();
                _gameHud.ShowResult();
            }
        }

        private void RefreshCountdown()
        {
            _fillAmountTime.fillAmount = _remaining / TimeToRelive;
            _timeLeftText.text = Mathf.CeilToInt(_remaining).ToString();
        }
    }
}
