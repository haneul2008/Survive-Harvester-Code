using System.Collections.Generic;
using UnityEngine;

namespace Code.HN.Weapons.Upgrades
{
    [CreateAssetMenu(fileName = "Upgrade list", menuName = "SO/Weapon/Upgrade/List", order = 200)]
    public class UpgradeListSO : ScriptableObject
    {
        public List<NeedResource> needResources;
        public List<UpgradeSO> upgrades;
    }
}