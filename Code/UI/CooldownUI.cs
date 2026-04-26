using Code.Core.EventBus;
using Code.HN.Events;
using UnityEngine;
using UnityEngine.UI;

namespace Code.HN.UI
{
    public enum CooldownEnum
    {
        Attack,
        Skill
    }

    public class CooldownUI : MonoBehaviour
    {
        [SerializeField] private CooldownEnum type;
        [SerializeField] private Image fill;

        private float _cooldown;
        private float _startTime;

        private void OnEnable()
        {
            if (type == CooldownEnum.Attack)
                Bus<PlayerAttackEvent>.OnEvent += OnAttackCooldown;
            else
                Bus<PlayerSkillEvent>.OnEvent += OnSkillCooldown;
        }

        private void OnDisable()
        {
            if (type == CooldownEnum.Attack)
                Bus<PlayerAttackEvent>.OnEvent -= OnAttackCooldown;
            else
                Bus<PlayerSkillEvent>.OnEvent -= OnSkillCooldown;
        }

        private void Update()
        {
            if (_cooldown <= 0f) return;

            float elapsed = Time.time - _startTime;
            float normalized = 1f - (elapsed / _cooldown);

            fill.fillAmount = Mathf.Clamp01(normalized);
        }

        private void SetCooldown(float cooldown)
        {
            _cooldown = cooldown;
            _startTime = Time.time;
            fill.fillAmount = 1f;
        }

        private void OnAttackCooldown(PlayerAttackEvent evt)
        {
            SetCooldown(evt.Cooldown);
        }

        private void OnSkillCooldown(PlayerSkillEvent evt)
        {
            SetCooldown(evt.Cooldown);
        }
    }
}