using System;
using Blade.Entities;
using UnityEngine;
using UnityEngine.InputSystem;
using static Controls;

namespace Code.HN.Players
{
    [CreateAssetMenu(fileName = "Player input", menuName = "SO/Input", order = 0)]
    public class PlayerInputSo : ScriptableObject, IPlayerActions, IEntityComponent
    {
        public Vector2 MovementKey { get; private set; }
        public Vector2 MouseScreenPos { get; private set; }
        public Vector2 MouseWorldPos { get; private set; }

        public event Action<bool> OnAttackKey;
        public event Action<bool> OnSkillKey;
        public event Action OnRollKeyPressed;
        public event Action OnTabKeyPressed;

        private Controls _controls;

        public void Initialize(Entity entity)
        {
        }

        private void OnEnable()
        {
            if (_controls == null)
            {
                _controls = new Controls();
                _controls.Player.SetCallbacks(this);
                _controls.Player.Enable();
            }
        }

        private void OnDisable()
        {
            _controls.Player.Disable();
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            MovementKey = context.ReadValue<Vector2>();
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if(context.performed)
                OnAttackKey?.Invoke(true);
            else if(context.canceled)
                OnAttackKey?.Invoke(false);
        }

        public void OnRoll(InputAction.CallbackContext context)
        {
            if(context.performed)
                OnRollKeyPressed?.Invoke();
        }

        public void OnTab(InputAction.CallbackContext context)
        {
            if(context.performed)
                OnTabKeyPressed?.Invoke();
        }

        public void OnPointer(InputAction.CallbackContext context)
        {
            MouseScreenPos = context.ReadValue<Vector2>();
            MouseWorldPos = Camera.main.ScreenToWorldPoint(MouseScreenPos);
        }

        public void OnSkill(InputAction.CallbackContext context)
        {
            if(context.performed)
                OnSkillKey?.Invoke(true);
            else if(context.canceled)
                OnSkillKey?.Invoke(false);
        }
    }
}