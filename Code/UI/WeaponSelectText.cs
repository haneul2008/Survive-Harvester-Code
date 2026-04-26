using System;
using Code.Core.EventBus;
using Code.Core.GameEvents;
using Code.San232.DaySystem;
using GondrLib.Dependencies;
using TMPro;
using UnityEngine;

namespace Code.HN.UI
{
    public class WeaponSelectText : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI text;

        [Inject] private GameCycleManager _cycleManager;

        private void Awake()
        {
            Bus<DayStartEvent>.OnEvent += HandleDayStart;
            Bus<NightStartEvent>.OnEvent += HandleNightStart;
        }

        private void OnDestroy()
        {
            Bus<DayStartEvent>.OnEvent -= HandleDayStart;
            Bus<NightStartEvent>.OnEvent -= HandleNightStart;
        }

        private void HandleDayStart(DayStartEvent evt)
        {
            if (_cycleManager.Day == 1)
                text.enabled = true;
        }

        private void HandleNightStart(NightStartEvent evt)
        {
            if (text.enabled)
                text.enabled = false;
        }
    }
}