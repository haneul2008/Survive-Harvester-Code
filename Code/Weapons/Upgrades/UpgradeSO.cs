using System;
using System.Collections.Generic;
using System.Reflection;
using Code.San232.ResourceSystem;
using Unity.Properties;
using UnityEngine;

namespace Code.HN.Weapons.Upgrades
{
    [Serializable]
    public struct NeedResource
    {
        public Sprite resourceSprite;
        public ResourceType targetResource;
        public int amount;
    }
    
    public abstract class UpgradeSO : ScriptableObject, IModifier
    {
        [field: SerializeField] public string PropertyPath { get; private set; }
        public Sprite upgradeIcon;
        [TextArea]
        public string upgradeDesc;

        public abstract void Apply(Weapon weapon);

        protected T GetPropertyValue<T>(Weapon weapon, out object target, out PropertyInfo propertyInfo)
        {
            string[] attributes = PropertyPath.Split('/'); //슬래시를 기준으로 나눠서 배열로 가져온다.
            
            Type type = weapon.GetType();
            target = weapon;
            //AttackConfig AttackRange AA
            //재귀적으로 내려가면서 타입을 찾는다.
            for (int i = 0; i < attributes.Length - 1; i++)
            {
                propertyInfo = type.GetProperty(attributes[i]);

                if (propertyInfo == null)
                {
                    Debug.LogError($"Unable to apply modifier to attribute " +
                                   $"{PropertyPath} because it does not contain a property named {weapon.name}.{attributes[i]}");
                    throw new InvalidPathException(attributes[i]);
                }
                
                target = propertyInfo.GetValue(target); //프로퍼티를 뽑아서 다시 타겟으로 가져온다.
                type = target.GetType(); //재귀적으로 계속 돌아간다.
            }

            propertyInfo = type.GetProperty(attributes[^1]); //마지막 원소가 진짜 원하는 프로퍼티임.
            if (propertyInfo == null)
            {
                Debug.LogError($"Unable to apply modifier {name} to attribute {PropertyPath} " +
                               $"because it does not exist on {weapon.name}.{attributes[^1]}");
                throw new InvalidPathException(attributes[^1]);
            }

            T returnValue = default;
            try
            {
                returnValue = (T)propertyInfo.GetValue(target);
            }
            catch (InvalidCastException )
            {
                Debug.LogError($"Expected {PropertyPath} to be an {typeof(T).FullName}, but it wasn't");
            }
            
            return returnValue;
        }
    }
}