using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.HN.Combat
{
    public class DamageCaster : MonoBehaviour
    {
        public int detectCount;
        public float range;
        public ContactFilter2D filter;

        private Collider2D[] _results;

        private void Awake()
        {
            _results = new Collider2D[detectCount];
        }

        public bool Cast(int damage, float knockbackForce, Transform knockbackStandard = null)
        {
            int cnt = Physics2D.OverlapCircle(transform.position, range, filter, _results);

            if (cnt == 0) return false;

            for (int i = 0; i < cnt; ++i)
            {
                CastDamage(damage, knockbackForce, _results[i], knockbackStandard);
            }

            return true;
        }

        public bool Cast(int damage, float knockbackForce, out List<Collider2D> results, Transform knockbackStandard = null)
        {
            results = null;
            int cnt = Physics2D.OverlapCircle(transform.position, range, filter, _results);

            if (cnt == 0) return false;

            results = new List<Collider2D>();
            for (int i = 0; i < cnt; ++i)
            {
                Collider2D target = _results[i];

                results.Add(target);
                CastDamage(damage, knockbackForce, target, knockbackStandard);
            }

            return true;
        }

        private void CastDamage(int damage, float knockbackForce, Collider2D target, Transform knockbackStandard)
        {
            if (target.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(damage, target.ClosestPoint(transform.position));
            }

            if (target.TryGetComponent(out IKnockbackable knockbackable))
            {
                Transform selfTrm = knockbackStandard == null ? transform : knockbackStandard;
                Vector2 dir = target.transform.position - selfTrm.position;
                knockbackable.Knockback(dir, knockbackForce);
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, range);
        }
    }
}