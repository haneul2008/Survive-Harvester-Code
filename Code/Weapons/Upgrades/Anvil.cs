using System;
using Code.Core.EventBus;
using Code.Core.GameEvents;
using Code.HN.ETC;
using Code.HN.Events;
using Code.HN.Players;
using Code.San232.DaySystem;
using DG.Tweening;
using EPOOutline;
using GondrLib.Dependencies;
using UnityEngine;

namespace Code.HN.Weapons.Upgrades
{
    public class Anvil : PointerObject
    {
        [SerializeField] private UpgradeType targetType;
        [SerializeField] private Outlinable outlinable;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private float fadeDuration;
        [SerializeField] private int appearDay;

        [Inject] private GameCycleManager _cycleManager;
        private bool _isEnable;

        protected override void Awake()
        {
            base.Awake();
            
            Bus<DayStartEvent>.OnEvent += HandleDayStart;
            Bus<NightStartEvent>.OnEvent += HandleNightStart;
            
            outlinable.enabled = false;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            
            Bus<DayStartEvent>.OnEvent -= HandleDayStart;
            Bus<NightStartEvent>.OnEvent -= HandleNightStart;
        }
        
        private void HandleNightStart(NightStartEvent evt)
        {
            _isEnable = false;
            outlinable.enabled = false;
            spriteRenderer.DOFade(0, fadeDuration);
        }

        private void HandleDayStart(DayStartEvent evt)
        {
            if(_cycleManager.Day < appearDay) return;
            
            _isEnable = true;
            spriteRenderer.DOFade(1, fadeDuration);
        }

        protected override void OnSelect()
        {
            if(_isEnable == false || _cycleManager.Day < appearDay) return;
            
            outlinable.enabled = true;
        }

        protected override void OnDeSelect()
        {
            if(_cycleManager.Day < appearDay) return;
            
            outlinable.enabled = false;
        }

        protected override void OnClick()
        {
            if(_isEnable == false) return;
            Bus<WeaponUpgradePopUpEvent>.Raise(new WeaponUpgradePopUpEvent(true, targetType));
        }
    }
}