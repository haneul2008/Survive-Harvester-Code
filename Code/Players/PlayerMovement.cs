using System;
using System.Collections;
using Blade.Entities;
using Blade.StatSystem;
using Code.HN.Weapons;
using DG.Tweening;
using UnityEngine;

namespace Code.HN.Players
{
    public class PlayerMovement : Movement, IAfterInitialize
    {
        [SerializeField] private Transform visual;
        [SerializeField] private StatSO moveSpeedStat;
        [SerializeField] private StatSO rollSpeedStat;
        [SerializeField] private StatSO rollCooldownStat;
        [SerializeField] private int rotateCount;

        public readonly float rollTime = 0.35f;

        private EntityStatCompo _statCompo;
        private float _rollSpeed;
        private float _rollCooldown;
        private float _lastRollTime = -999f;
        private Coroutine _rollCoroutine;
        private Player _player;
        private PlayerWeaponHolder _weaponHolder;

        public override void Initialize(Entity entity)
        {
            base.Initialize(entity);

            _player = _entity as Player;
            _weaponHolder = _player.GetCompo<PlayerWeaponHolder>();
        }

        public void AfterInitialize()
        {
            _statCompo = _entity.GetCompo<EntityStatCompo>();

            if (_statCompo.TryGetStat(moveSpeedStat, out StatSO realMoveStat))
                _speed = realMoveStat.BaseValue;

            if (_statCompo.TryGetStat(rollSpeedStat, out StatSO realRollSpeedStat))
                _rollSpeed = realRollSpeedStat.BaseValue;

            if (_statCompo.TryGetStat(rollCooldownStat, out StatSO realRollCooldownStat))
                _rollCooldown = realRollCooldownStat.BaseValue;
        }

        private void OnDestroy()
        {
            if (_rollCoroutine != null)
                StopCoroutine(_rollCoroutine);
        }

        public bool CanRoll() => _lastRollTime + _rollCooldown < Time.time;

        public void Roll(Vector2 dir)
        {
            _rollCoroutine = StartCoroutine(RollCoroutine());
            _rigid.AddForce(dir * _rollSpeed, ForceMode2D.Impulse);
            _lastRollTime = Time.time;
        }

        private IEnumerator RollCoroutine()
        {
            _player.GetCompo<PlayerHealth>().CanDamageable = false;
            _player.CanFlip = false;
            _weaponHolder.OnRoll(true);

            float timer = 0;
            float divideTime = 0.02f;
            WaitForSeconds waitTime = new WaitForSeconds(divideTime);
            float rotateAmount = 360f * rotateCount / (rollTime / divideTime);
            
            while (true)
            {
                yield return waitTime;
                
                if(timer >= rollTime) break;

                timer += divideTime;

                Vector3 localAngle = _entity.transform.localEulerAngles;
                localAngle.z += rotateAmount;
                _entity.transform.localEulerAngles = localAngle;
            }
            
            _entity.transform.localEulerAngles = Vector3.zero;

            _player.CanFlip = true;
            _weaponHolder.OnRoll(false);
            _player.GetCompo<PlayerHealth>().CanDamageable = true;
        }
    }
}