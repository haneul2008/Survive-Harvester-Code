using System;
using System.Reflection;
using Code.HN.Weapons;
using Code.HN.Weapons.Upgrades;
using Unity.Properties;
using UnityEngine;

namespace Code.TechTree
{
    [CreateAssetMenu(fileName = "Add integer", menuName = "SO/Weapon/Upgrade/Additive int", order = 150)]
    public class AdditiveIntModifierSO : UpgradeSO
    {
        [field: SerializeField] public int Amount { get; private set; }
        
        public override void Apply(Weapon weapon)
        {
            try
            {
                int currentValue = GetPropertyValue<int>(weapon, out object target, out PropertyInfo propertyInfo);
                currentValue += Amount;
                propertyInfo.SetValue(target, currentValue); //더한 값을 다시 넣어준다.
                Debug.Log($"Update value : {currentValue}");
            }
            catch (InvalidPathException)
            {
                
            }    
        }
    }
}