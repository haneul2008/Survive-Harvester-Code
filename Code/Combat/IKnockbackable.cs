using UnityEngine;

namespace Code.HN.Combat
{
    public interface IKnockbackable
    {
        public void Knockback(Vector2 dir, float force);
    }
}