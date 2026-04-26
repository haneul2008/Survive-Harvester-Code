using System;
using Code.Core.EventBus;
using Code.Core.GameEvents;
using Code.HN.Players;
using Code.San232.DaySystem;
using DG.Tweening;
using EPOOutline;
using GondrLib.Dependencies;
using UnityEngine;

namespace Code.HN.ETC
{
    public class HealObject : PointerObject
    {
        [SerializeField] private int healAmount = 50;
        [SerializeField] private Outlinable outlinable;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private int minDay;

        [Inject] private GameCycleManager _cycleManager;
        [Inject] private Player _player;
        private bool _isUsed;

        protected override void Awake()
        {
            base.Awake();

            Bus<DayStartEvent>.OnEvent += HandleDayStart;
            Bus<NightStartEvent>.OnEvent += HandleNightStart;
        }

        private void Start()
        {
            Disable();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            
            Bus<DayStartEvent>.OnEvent -= HandleDayStart;
            Bus<NightStartEvent>.OnEvent -= HandleNightStart;
        }

        private void HandleNightStart(NightStartEvent evt)
        {
            Disable();
        }

        private void HandleDayStart(DayStartEvent evt)
        {
            if(minDay > _cycleManager.Day) return;
            
            spriteRenderer.DOFade(1, 0.5f).OnComplete(() => _isUsed = false);
        }

        protected override void OnSelect()
        {
            if(_isUsed) return;
            outlinable.enabled = true;
        }

        protected override void OnDeSelect()
        {
            if(_isUsed) return;
            outlinable.enabled = false;
        }

        protected override void OnClick()
        {
            if(_isUsed) return;

            _player.GetCompo<PlayerHealth>().Heal(50);
            Disable();
        }

        private void Disable()
        {
            _isUsed = true;
            outlinable.enabled = false;
            spriteRenderer.DOFade(0, 0.5f);
        }
    }
}