using System;
using System.Collections.Generic;
using Code.Core.EventBus;
using Code.Core.GameEvents;
using GondrLib.Dependencies;
using UnityEngine;
using UnityEngine.Serialization;

namespace Code.HN.Weapons.Upgrades
{
    public enum UpgradeType
    {
        Stat,
        Special
    }
    
    [Serializable]
    public struct UpgradeInfo
    {
        public WeaponDataSO targetWeapon;
        public List<UpgradeListSO> statUpgrades;
        public List<UpgradeListSO> specialUpgrades;
    }
    
    [Provide]
    public class UpgradeManager : MonoBehaviour, IDependencyProvider
    {
        [SerializeField] private List<UpgradeInfo> upgradeList;

        private readonly Dictionary<WeaponDataSO, int> _statLevelPairs = new Dictionary<WeaponDataSO, int>();
        private readonly Dictionary<WeaponDataSO, int> _specialLevelPairs = new Dictionary<WeaponDataSO, int>();
        private readonly Dictionary<WeaponDataSO, List<UpgradeListSO>> _statUpgradePairs = new Dictionary<WeaponDataSO, List<UpgradeListSO>>();
        private readonly Dictionary<WeaponDataSO, List<UpgradeListSO>> _specialUpgradePairs = new Dictionary<WeaponDataSO, List<UpgradeListSO>>();

        private void Awake()
        {
            foreach (UpgradeInfo info in upgradeList)
            {
                _statLevelPairs.Add(info.targetWeapon, 0);
                _specialLevelPairs.Add(info.targetWeapon, 0);
                
                _statUpgradePairs.Add(info.targetWeapon, info.statUpgrades);
                _specialUpgradePairs.Add(info.targetWeapon, info.specialUpgrades);
            }
        }

        public void Upgrade(UpgradeType upgradeType, Weapon weapon)
        {
            switch (upgradeType)
            {
                case UpgradeType.Stat:
                {
                    if (_statLevelPairs.TryGetValue(weapon.WeaponData, out int level))
                    {
                        UpgradeListSO list = _statUpgradePairs[weapon.WeaponData][level];
                        foreach (UpgradeSO upgrade in list.upgrades)
                        {
                            upgrade.Apply(weapon);
                        }
                        foreach (NeedResource needResource in list.needResources)
                        {
                            Bus<ChangeResourceEvent>.Raise(new ChangeResourceEvent(needResource.targetResource, -needResource.amount));
                        }
                        _statLevelPairs[weapon.WeaponData]++;
                    }

                    break;
                }
                
                case UpgradeType.Special:
                {
                    if (_specialLevelPairs.TryGetValue(weapon.WeaponData, out int level))
                    {
                        UpgradeListSO list = _specialUpgradePairs[weapon.WeaponData][level];
                        foreach (UpgradeSO upgrade in list.upgrades)
                            upgrade.Apply(weapon);
                
                        foreach (NeedResource needResource in list.needResources)
                        {
                            Bus<ChangeResourceEvent>.Raise(new ChangeResourceEvent(needResource.targetResource, -needResource.amount));
                        }
                        
                        _specialLevelPairs[weapon.WeaponData]++;
                    }

                    break;
                }
            }
        }

        public UpgradeListSO GetNextUpgradeInfo(UpgradeType upgradeType, WeaponDataSO weaponData)
        {
            switch (upgradeType)
            {
                case UpgradeType.Stat:
                {
                    if (_statLevelPairs.TryGetValue(weaponData, out int level))
                    {
                        if (level >= _statUpgradePairs[weaponData].Count) return null;

                        return _statUpgradePairs[weaponData][level];
                    }
                    
                    return null;
                }
                
                case UpgradeType.Special:
                {
                    if (_specialLevelPairs.TryGetValue(weaponData, out int level))
                    {
                        if (level >= _specialUpgradePairs[weaponData].Count) return null;

                        return _specialUpgradePairs[weaponData][level];
                    }
                    
                    return null;
                }
            }

            return null;
        }
    }
}