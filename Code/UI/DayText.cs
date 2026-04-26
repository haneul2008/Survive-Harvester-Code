using System;
using Code.Core.EventBus;
using Code.Core.GameEvents;
using Code.San232.DaySystem;
using GondrLib.Dependencies;
using TMPro;
using UnityEngine;

namespace Code.HN.UI
{
    public class DayText : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI dayText;
        [Inject] private GameCycleManager _cycleManager;

        private void Awake()
        {
            Bus<DayStartEvent>.OnEvent += HandleDayStart;
        }

        private void OnDestroy()
        {
            Bus<DayStartEvent>.OnEvent -= HandleDayStart;
        }

        private void HandleDayStart(DayStartEvent evt)
        {
            dayText.SetText($"Day {_cycleManager.Day}");
        }
    }
}