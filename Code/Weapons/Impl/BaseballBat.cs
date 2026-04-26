using System;
using System.Collections;
using System.Collections.Generic;
using Code.Core.EventBus;
using Code.HN.Events;
using DG.Tweening;
using EPOOutline;
using UnityEngine;
using Ami.Extension;
using Code.Core.GameEvents;
using Code.HN.Combat;
using Code.HN.Effects;
using GondrLib.ObjectPool.RunTime;
using UnityEngine.Serialization;

namespace Code.HN.Weapons.Impl
{
    public class BaseballBat : PlayerWeapon
    {
        [field: SerializeField] public float MaxChargeTime { get; private set; }
        [field: SerializeField] public float AttackAngle { get; private set; }
        [field: SerializeField] public float AttackDuration { get; private set; }
        [field: SerializeField] public float SkillKnockbackForce { get; private set; }
        [field: SerializeField] public int SkillDamage { get; private set; }
        [field: SerializeField] public float RollAttackKnockback { get; private set; }
        public bool CanRollAttack { get; private set; }

        [SerializeField] private Transform visualTrm;
        [SerializeField] private float visualRotateAngle;
        [SerializeField] private float attackInputDelay;
        [SerializeField] private Outlinable outlinable;
        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private PoolItemSO hitEffect;
        [SerializeField] private float rollAttackAngle = 32;
        [SerializeField] private Vector3 rollAttackPos = new Vector3(0.7f, 2f, 0);
        [SerializeField] private DamageCaster rollAttackCaster;
        
        public bool CanHomeRunSlow { get; private set; }

        private Tween _attackTween;
        private bool _isAttack;
        private bool _isActiveSkill;
        private bool _isRollAttack;
        private float _chargeTimer;
        private bool _isCharging;
        private Vector3 _originVisualRot;
        private DirectionalGradient gradient;

        private void Awake()
        {
            _originVisualRot = visualTrm.eulerAngles;
            gradient = GetComponent<DirectionalGradient>();
            _originVisualRot = visualTrm.eulerAngles;

            Bus<DayStartEvent>.OnEvent += HandleDayStart;
        }
        
        private void OnDestroy()
        {
            _attackTween?.Kill();
            
            Bus<DayStartEvent>.OnEvent -= HandleDayStart;
        }

        private void HandleDayStart(DayStartEvent evt)
        {
            if(_isCharging)
                Attack(false);
        }

        public override void Attack(bool isPressed)
        {
            if (_isAttack) return;

            if (isPressed)
            {
                _chargeTimer = 0;
                _isCharging = true;
            }
            else if (_isCharging)
            {
                _isCharging = false;
                _isAttack = true;
                CanLookMouse = false;

                Swing(false);
            }
        }

        private void Swing(bool isSkill, bool useOutLine = false, float speedMultiplier = 1f)
        {
            Vector3 endValue = transform.localEulerAngles;
            endValue.z += AttackAngle;

            float chargeMultiplier = 1 + _chargeTimer / MaxChargeTime;
            int totalDamage = isSkill ? SkillDamage : (int)(Damage * chargeMultiplier);
            float knockbackForce = isSkill?
                SkillKnockbackForce : WeaponData.knockbackForce * chargeMultiplier;
            if (damageCaster.Cast(totalDamage, knockbackForce, out List<Collider2D> results, _player.transform))
            {
                foreach (Collider2D obj in results)
                {
                    Vector2 pos = obj.ClosestPoint(_player.transform.position);
                    PoolingEffect effect = PoolManagerMono.Instance.Pop<PoolingEffect>(hitEffect);

                    Vector2 dir = obj.transform.position - _player.transform.position;
                    float z = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                    
                    effect.PlayEffect(pos, z + 90, true);
                }
            }

            if (useOutLine) outlinable.enabled = true;
            
            _attackTween = transform.DOLocalRotate(endValue, AttackDuration * speedMultiplier)
                .OnComplete(() => AttackRecovery(isSkill, useOutLine, speedMultiplier));
            visualTrm.DOLocalRotate(_originVisualRot + new Vector3(0, 0, visualRotateAngle),
                AttackDuration * speedMultiplier);
            Bus<PlayerBatChargeEvent>.Raise(new PlayerBatChargeEvent(0));
        }

        private void AttackRecovery(bool isSkill, bool useOutLine, float speedMultiplier)
        {
            Vector3 origin = transform.localEulerAngles;
            origin.z -= AttackAngle;

            _attackTween = transform.DOLocalRotate(origin, AttackDuration / 2).OnComplete(() =>
            {
                CanLookMouse = true;

                if (isSkill)
                {
                    _lastSkillTime = Time.time;
                    _isActiveSkill = false;
                }
                else
                {
                    _lastAttackTime = Time.time;
                    OnAttackEvent?.Invoke();
                    Bus<PlayerAttackEvent>.Raise(new PlayerAttackEvent(AttackCooldown));
                    _isAttack = false;
                }
                
                if (useOutLine) outlinable.enabled = false;
            });
            visualTrm.DOLocalRotate(_originVisualRot, AttackDuration * speedMultiplier / 2);
        }

        protected override void Update()
        {
            base.Update();

            if (_isCharging)
            {
                _chargeTimer = Mathf.Clamp(_chargeTimer + Time.deltaTime, 0, MaxChargeTime);
                Bus<PlayerBatChargeEvent>.Raise(new PlayerBatChargeEvent(_chargeTimer / MaxChargeTime));
                gradient.SetGradientValue(_chargeTimer + (_chargeTimer * 0.25f));
            }
            else
            {
                gradient.SetGradientValue(0f);
            }
        }

        public override void PassiveSKill()
        {
        }

        public override void ActiveSkill(bool isPressed)
        {
            if (isPressed == false || _isActiveSkill) return;

            OnSkillEvent?.Invoke();
            _isActiveSkill = true;
            CanLookMouse = false;
            Swing(true, true, 0.75f);
        }

        public override bool CanAttack()
        {
            return base.CanAttack() && _isActiveSkill == false && _isRollAttack == false;
        }

        public override bool CanActiveSkill()
        {
            return base.CanActiveSkill() && _isCharging == false && _isAttack == false && _isRollAttack == false;
        }

        public override void OnRoll(bool isRoll)
        {
            base.OnRoll(isRoll);
            
            if(isRoll || CanRollAttack == false) return;

            CanLookMouse = false;
            _isRollAttack = true;
            float originZ = visualTrm.localEulerAngles.z;
            Vector3 originPos = visualTrm.localPosition;
            visualTrm.localEulerAngles = new Vector3(0, 0, rollAttackAngle);
            visualTrm.localPosition = rollAttackPos;
            outlinable.enabled = true;
            StartCoroutine(RollCoroutine(originPos, originZ));
        }

        private IEnumerator RollCoroutine(Vector3 originPos, float origin)
        {
            WaitForSeconds ws = new WaitForSeconds(0.01f);
            rollAttackCaster.Cast(Damage * 2, RollAttackKnockback);

            for (int i = 0; i < 24; ++i)
            {
                Vector3 angle = transform.eulerAngles;
                angle.z += 15;
                transform.eulerAngles = angle;
                yield return ws;
            }

            visualTrm.localEulerAngles = new Vector3(0, 0, origin);
            visualTrm.localPosition = originPos;
            CanLookMouse = true;
            _isRollAttack = false;
            outlinable.enabled = false;
        }
    }
}