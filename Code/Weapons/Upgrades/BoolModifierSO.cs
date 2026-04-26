using System.Reflection;
using Unity.Properties;
using UnityEngine;

namespace Code.HN.Weapons.Upgrades
{
    [CreateAssetMenu(fileName = "Change bool", menuName = "SO/Weapon/Upgrade/Change bool", order = 152)]
    public class BoolModifierSO : UpgradeSO
    {
        [field:SerializeField] public bool Target { get; private set; }
        
        public override void Apply(Weapon weapon)
        {
            try
            {
                GetPropertyValue<bool>(weapon, out object target, out PropertyInfo propertyInfo);
                propertyInfo.SetValue(target, Target);
                Debug.Log($"Update value : {Target}");
            }
            catch (InvalidPathException)
            {
                
            }    
        }
    }
}