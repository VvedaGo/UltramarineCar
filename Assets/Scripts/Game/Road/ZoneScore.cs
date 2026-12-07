using UnityEngine;

namespace Game.Road
{
    public sealed class ZoneScore : MonoBehaviour
    {
        private bool _visited;

        public bool TryVisit()
        {
            if (_visited)
                return false;

            _visited = true;
            return true;
        }
    }
}
