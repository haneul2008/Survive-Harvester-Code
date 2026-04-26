using System;
using Code.Core.EventBus;
using Code.Core.GameEvents;
using Code.HN.Combat;
using Code.HN.Effects;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.HN.Weapons.Impl
{
    public class SniperBullet : MonoBehaviour, IPoolable
    {
        [field: SerializeField] public PoolItemSO PoolItem { get; private set; }
        [field: SerializeField] public PoolItemSO BloodEffect { get; private set; }
        public GameObject GameObject => gameObject;

        [SerializeField] private LayerMask wallLayer;
        
        private Pool _myPool;
        private Rigidbody2D _rigid;
        private Vector2 _dir;
        private float _speed;
        private int _damage;
        private bool _isDead;
        private bool _canPenetrable;

        private void Awake()
        {
            _rigid = GetComponent<Rigidbody2D>();
        }
        
        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
        }

        public void Initialize(Vector2 pos, Vector2 dir, float speed, int damage, bool canPenetrable)
        {
            transform.position = pos;
            _dir = dir;
            _speed = speed;
            _damage = damage;
            _canPenetrable = canPenetrable;
        }

        private void Update()
        {
            if(_isDead) return;
            
            _rigid.linearVelocity = _dir * _speed;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_isDead) return;
            
            if (other.gameObject.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(_damage, _dir);
                PoolingEffect effect = PoolManagerMono.Instance.Pop<PoolingEffect>(BloodEffect);
                
                Vector2 dir = other.transform.position - transform.position;
                float z = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                
                effect.PlayEffect(other.ClosestPoint(transform.position), z, true);
                
                if(_canPenetrable == false) GoToPool();
            }
            else if ((wallLayer & (1 << other.gameObject.layer)) > 0)
            {
                GoToPool();
            }
        }

        private void GoToPool()
        {
            _myPool.Push(this);
            Bus<DayStartEvent>.OnEvent -= HandleDayStart;
        }
        
        public void ResetItem()
        {
            _isDead = false;
            Bus<DayStartEvent>.OnEvent += HandleDayStart;
        }

        private void HandleDayStart(DayStartEvent evt)
        {
            GoToPool();
        }
    }
}