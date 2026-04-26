using Code.Core.EventBus;
using Code.HN.ETC;
using Code.HN.Events;
using Code.HN.Events.WeaponInfoUIPopU;
using Code.HN.Players;
using DG.Tweening;
using EPOOutline;
using GondrLib.Dependencies;
using UnityEngine;

namespace Code.HN.Weapons
{
    public class WeaponItem : PointerObject
    {
        [SerializeField] private WeaponDataSO weaponData;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Outlinable outlinable;

        [Inject] private Player _player;

        private bool _isWeaponSelected;
        
        protected override void Awake()
        {
            base.Awake();

            Bus<WeaponChangeEvent>.OnEvent += HandleWeaponChange;

            outlinable.enabled = false;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            
            Bus<WeaponChangeEvent>.OnEvent -= HandleWeaponChange;
        }

        protected override void OnSelect()
        {
            if(_isWeaponSelected) return;
            
            Bus<WeaponInfoUIPopUpEvent>.Raise(new WeaponInfoUIPopUpEvent(weaponData, true));
            outlinable.enabled = true;
        }

        protected override void OnDeSelect()
        {
            outlinable.enabled = false;
        }

        protected override void OnClick()
        {
            if(_isWeaponSelected) return;
            
            Bus<WeaponChangeEvent>.Raise(new WeaponChangeEvent(weaponData.weaponName));
            _player.GetCompo<PlayerWeaponHolder>().ChangeWeapon(weaponData.weaponName);
        }

        private void HandleWeaponChange(WeaponChangeEvent evt)
        {
            _isWeaponSelected = true;
            outlinable.enabled = false;
            spriteRenderer.DOFade(0, 0.5f).OnComplete(() => Destroy(gameObject));
        }
    }
}