using System;
using System.Collections.Generic;
using Code.Core.EventBus;
using Code.Core.GameEvents;
using Code.HN.Combat;
using Code.HN.Effects;
using DG.Tweening;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.HN.Weapons.Impl
{
    public class Trap : MonoBehaviour, IPoolable
    {
        [field:SerializeField] public PoolItemSO PoolItem { get; private set; }
        public GameObject GameObject => gameObject;
        
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite openSprite;
        [SerializeField] private Sprite closeSprite;
        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private LayerMask targetLayer;
        [SerializeField] private PoolItemSO explosionItem;
        [SerializeField] private float fadeDuration = 0.5f;
        
        private float _trapRange;
        private float _lifeTime;
        private int _damage;
        private float _knockbackPower = 3;
        private bool _isTriggered;
        private float _spawnTime;
        private Pool _myPool;

        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
            spriteRenderer.color = new Color(1, 1, 1, 0);
        }
        
        public void Initialize(Vector2 pos, float trapRange, int damage, float lifeTime)
        {
            transform.position = pos;
            _trapRange = trapRange;
            _lifeTime = lifeTime;
            _damage = damage;
            _spawnTime = Time.time;

            damageCaster.range = _trapRange;
            
            spriteRenderer.DOFade(1, fadeDuration);
        }

        private void Update()
        {
            if (_isTriggered == false && _spawnTime + _lifeTime < Time.time)
            {
                _isTriggered = true;
                GoToPool();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if(_isTriggered) return;

            if ((targetLayer & (1 << other.gameObject.layer)) > 0)
            {
                PoolingEffect effect = PoolManagerMono.Instance.Pop<PoolingEffect>(explosionItem);
                effect.PlayEffect(transform.position, 0);
                _isTriggered = true;

                if (damageCaster.Cast(_damage, _knockbackPower, out List<Collider2D> results))
                {
                    print("Cast");
                    foreach (Collider2D target in results)
                    {
                        if (target.TryGetComponent(out Enemy enemy))
                        {
                            //슬로우
                        }
                    }
                }
                
                GoToPool();
            }
        }

        private void GoToPool()
        {
            spriteRenderer.sprite = closeSprite;
            spriteRenderer.DOFade(0, fadeDuration).OnComplete(() => _myPool.Push(this));
            Bus<DayStartEvent>.OnEvent -= HandleDayStart;
        }

        public void ResetItem()
        {
            _isTriggered = false;
            spriteRenderer.sprite = openSprite;
            Bus<DayStartEvent>.OnEvent += HandleDayStart;
        }

        private void HandleDayStart(DayStartEvent evt)
        {
            GoToPool();
        }
    }
}