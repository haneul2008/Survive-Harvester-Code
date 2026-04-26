using System;
using System.Collections.Generic;
using Code.Core.EventBus;
using Code.Core.GameEvents;
using Code.HN.Events;
using DG.Tweening;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.HN.Weapons.Impl
{
    public class SniperRifle : PlayerWeapon
    {
        [field: SerializeField] public float BulletSpeed { get; private set; }
        [field: SerializeField] public float LifeTime { get; private set; }
        [field: SerializeField] public int TrapDamage { get; private set; }
        [field: SerializeField] public float TrapRange { get; private set; }
        public bool CanPenetrable { get; private set; }

        [SerializeField] private PoolItemSO bulletItem;
        [SerializeField] private PoolItemSO trapItem;
        [SerializeField] private Transform pivotTrm;
        [SerializeField] private Transform fireTrm;
        [SerializeField] private float recoilPower;
        [SerializeField] private float recoilDuration;

        private Tween _recoilTween;

        private void Awake()
        {
        }

        private void OnDestroy()
        {
            _recoilTween?.Kill();
        }

        public override void PassiveSKill()
        {
        }

        public override void Attack(bool isPressed)
        {
            if (isPressed == false) return;

            Vector2 dir = (_input.MouseWorldPos - (Vector2)transform.position).normalized;
            
            SniperBullet bullet = PoolManagerMono.Instance.Pop<SniperBullet>(bulletItem);
            bullet.Initialize(fireTrm.position, dir, BulletSpeed, Damage, CanPenetrable);
            
            _recoilTween = pivotTrm.DOLocalMoveX(recoilPower, recoilDuration)
                .SetLoops(2, LoopType.Yoyo);

            OnAttackEvent?.Invoke();
            
            Bus<PlayerAttackEvent>.Raise(new PlayerAttackEvent(AttackCooldown));
            _lastAttackTime = Time.time;
        }

        public override void ActiveSkill(bool isPressed)
        {
            if(isPressed == false) return;
            
            OnSkillEvent?.Invoke();
            Trap trap = PoolManagerMono.Instance.Pop<Trap>(trapItem);
            trap.Initialize(_input.MouseWorldPos, TrapRange, TrapDamage, LifeTime);
            _lastSkillTime = Time.time;
        }
    }
}