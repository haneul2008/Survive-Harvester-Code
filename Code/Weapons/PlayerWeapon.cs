using System;
using Blade.Entities;
using Code.GondrLib.Entities;
using Code.HN.Players;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Code.HN.Weapons
{
    public abstract class PlayerWeapon : Weapon
    {
        public UnityEvent OnAttackEvent;
        public UnityEvent OnSkillEvent;
        
        public bool CanLookMouse { get; set; } = true;

        public float AttackCooldown { get; protected set; }
        public float SkillCooldown { get; protected set; }
        public int Damage { get; protected set; }

        [SerializeField] protected FlipHelper flipHelper;

        protected Player _player;
        protected PlayerInputSo _input;
        protected float _lastAttackTime = -999f;
        protected float _lastSkillTime = -999f;

        public virtual void Initialize(Player player)
        {
            AttackCooldown = WeaponData.attackCooldown;
            SkillCooldown = WeaponData.skillCooldown;
            Damage = WeaponData.damage;

            _player = player;
            _input = _player.GetCompo<PlayerInputSo>();
            flipHelper.Initialize(_player);
        }

        protected virtual void Update()
        {
            LookAtMouse();
        }

        public virtual void OnRoll(bool isRoll)
        {
            gameObject.SetActive(!isRoll);
        }

        private void LookAtMouse()
        {
            if (CanLookMouse == false) return;

            Vector2 dir = _input.MouseWorldPos - (Vector2)_player.transform.position;
            float z = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            Vector3 playerAngle = _player.transform.eulerAngles;

            if (Mathf.Approximately(playerAngle.y, 0f))
                z += 180;
            else
                z *= -1;

            transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, z);
        }

        public override bool CanAttack() => _lastAttackTime + AttackCooldown < Time.time;

        public override bool CanActiveSkill() => _lastSkillTime + SkillCooldown < Time.time && CanUseActiveSkill;
    }
}