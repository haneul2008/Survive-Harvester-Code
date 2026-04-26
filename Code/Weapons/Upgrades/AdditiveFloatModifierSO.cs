using System.Reflection;
using Unity.Properties;
using UnityEngine;

namespace Code.HN.Weapons.Upgrades
{
    [CreateAssetMenu(fileName = "Add float", menuName = "SO/Weapon/Upgrade/Additive float", order = 151)]
    public class AdditiveFloatModifierSO : UpgradeSO
    {
        [field: SerializeField] public float Amount { get; private set; }
        
        
        public override void Apply(Weapon weapon)
        {
            try
            {
                float currentValue = GetPropertyValue<float>(weapon, out object target, out PropertyInfo propertyInfo);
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