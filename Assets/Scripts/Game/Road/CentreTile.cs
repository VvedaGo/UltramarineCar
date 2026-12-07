using UnityEngine;

namespace Game.Road
{
    public sealed class CentreTile : MonoBehaviour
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
