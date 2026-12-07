using System;

namespace StaticData
{
    [Serializable]
    public sealed class PlayerProgress
    {
        public int MaxScore;
        public int CountCoins;

        public void RecordScore(int score) => MaxScore = Math.Max(MaxScore, score);

        public void AddCoins(int count)
        {
            CountCoins = (int)Math.Min(int.MaxValue, (long)CountCoins + Math.Max(0, count));
        }

        public bool TrySpendCoins(int count)
        {
            if (count <= 0 || count > CountCoins)
                return false;

            CountCoins -= count;
            return true;
        }
    }
}
