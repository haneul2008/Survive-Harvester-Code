using UnityEngine;

namespace Code.HN.Extensions
{
    public static class VectorExtensions
    {
        public static bool IsApproximately(this Vector2 a, Vector2 b)
        {
            return Mathf.Approximately(a.x, b.x) && Mathf.Approximately(a.y, b.y);
        }
    }
}