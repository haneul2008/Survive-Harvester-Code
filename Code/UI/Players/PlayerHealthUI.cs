using System;
using Code.Core.EventBus;
using Code.HN.Events;
using TMPro;
using UnityEngine;

namespace Code.HN.UI.Players
{
    public class PlayerHealthUI : MonoBehaviour
    {
        [SerializeField] private RectTransform fillTrm;
        [SerializeField] private TextMeshProUGUI healthText;
        
        private void Awake()
        {
            Bus<PlayerHealthChangedEvent>.OnEvent += HandleDamaged;
        }

        private void OnDestroy()
        {
            Bus<PlayerHealthChangedEvent>.OnEvent -= HandleDamaged;
        }

        private void HandleDamaged(PlayerHealthChangedEvent evt)
        {
            float normalized = (float)evt.CurrentHealth / evt.MaxHealth;
            normalized = Mathf.Clamp(normalized, 0f, 1f);
            fillTrm.localScale = new Vector3(normalized, 1, 1);
            
            healthText.SetText($"{evt.CurrentHealth}/{evt.MaxHealth}");
        }
    }
}