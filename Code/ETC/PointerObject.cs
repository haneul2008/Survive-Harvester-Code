using System;
using Code.HN.Players;
using UnityEngine;

namespace Code.HN.ETC
{
    public abstract class PointerObject : MonoBehaviour
    {
        [SerializeField] protected PlayerInputSo input;
        
        protected bool _isSelected;

        protected virtual void Awake()
        {
            input.OnAttackKey += HandleAttack;
        }

        protected virtual void OnDestroy()
        {
            input.OnAttackKey -= HandleAttack;
        }

        private void HandleAttack(bool isPressed)
        {
            if(isPressed && _isSelected)
                OnClick();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Pointer"))
            {
                _isSelected = true;
                OnSelect();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Pointer"))
            {
                _isSelected = false;
                OnDeSelect();
            }
        }

        protected abstract void OnSelect();
        protected abstract void OnDeSelect();
        protected abstract void OnClick();
    }
}