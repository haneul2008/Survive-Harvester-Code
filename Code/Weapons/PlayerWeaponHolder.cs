using System;
using System.Collections.Generic;
using Blade.Entities;
using Code.Core.EventBus;
using Code.HN.Events;
using Code.HN.Players;
using Code.San232.DaySystem;
using GondrLib.Dependencies;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Code.HN.Weapons
{
    public class PlayerWeaponHolder : MonoBehaviour, IEntityComponent, IAfterInitialize
    {
        public PlayerWeapon CurrentWeapon { get; private set; }
        
        [SerializeField] private GameObject[] weapons;

        private readonly Dictionary<string, PlayerWeapon> _weaponPairs = new Dictionary<string, PlayerWeapon>();

        [Inject] private GameCycleManager _cycleManager;
        
        private Player _player;
        private bool _wasMouseDownOnUI;
        
        public void Initialize(Entity entity)
        {
            _player = entity as Player;
            
            foreach (GameObject weapon in weapons)
            {
                GameObject obj = Instantiate(weapon, transform);
                obj.SetActive(false);
                
                PlayerWeapon newWeapon = obj.GetComponent<PlayerWeapon>();
                newWeapon.Initialize(_player);
                
                _weaponPairs.Add(newWeapon.WeaponData.weaponName, newWeapon);
            }
        }

        public void AfterInitialize()
        {
            PlayerInputSo input = _player.GetCompo<PlayerInputSo>();
            input.OnAttackKey += HandleAttackKey;
            input.OnSkillKey += HandleSkillKey;
        }

        private void OnDestroy()
        {
            PlayerInputSo input = _player.GetCompo<PlayerInputSo>();
            input.OnAttackKey -= HandleAttackKey;
            input.OnSkillKey -= HandleSkillKey;
        }

        private void Update()
        {
            _wasMouseDownOnUI = EventSystem.current.IsPointerOverGameObject();
        }

        public void OnRoll(bool isRoll)
        {
            if(CurrentWeapon == null || _wasMouseDownOnUI) return;
            CurrentWeapon.OnRoll(isRoll);
        }
        
        private void HandleAttackKey(bool isPressed)
        {
            if(CurrentWeapon == null || (CurrentWeapon != null && CurrentWeapon.CanAttack() == false) 
                                     || _wasMouseDownOnUI || _cycleManager.IsDay) return;
            CurrentWeapon?.Attack(isPressed);
        }

        private void HandleSkillKey(bool isPressed)
        {
            if(CurrentWeapon == null || (CurrentWeapon != null && CurrentWeapon.CanActiveSkill() == false) || _wasMouseDownOnUI) return;
            CurrentWeapon?.ActiveSkill(isPressed);
            Bus<PlayerSkillEvent>.Raise(new PlayerSkillEvent(CurrentWeapon.SkillCooldown));
        }

        public void ChangeWeapon(string weaponName)
        {
            if (_weaponPairs.TryGetValue(weaponName, out PlayerWeapon weapon))
            {
                CurrentWeapon?.DeSelect();
                CurrentWeapon = weapon;
                CurrentWeapon?.Select();
                Bus<WeaponChangeEvent>.Raise(new WeaponChangeEvent(CurrentWeapon.WeaponData.weaponName));
            }
        }
    }
}