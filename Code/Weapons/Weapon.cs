using UnityEngine;
using UnityEngine.Events;

namespace Code.HN.Weapons
{
    public abstract class Weapon : MonoBehaviour
    {
        public UnityEvent OnSelectEvent;
        public UnityEvent OnDeSelectEvent;
        
        [field:SerializeField] public WeaponDataSO WeaponData { get; private set; }

        public bool CanUseActiveSkill { get; protected set; }
        
        public virtual void Select()
        {
            OnSelectEvent?.Invoke();
            gameObject.SetActive(true);
        }
        
        public virtual void DeSelect()
        {
            OnDeSelectEvent?.Invoke();
            gameObject.SetActive(false);
        }

        public abstract bool CanAttack();
        public abstract bool CanActiveSkill();
        public abstract void PassiveSKill();
        public abstract void Attack(bool isPressed);
        public abstract void ActiveSkill(bool isPressed);
    }
}