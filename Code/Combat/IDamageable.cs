using UnityEngine;

namespace Code.HN.Combat
{
    public interface IDamageable
    {
        public void TakeDamage(int damage, Vector2 hitPosition);
    }
}