using Code.HN.Weapons;
using Code.HN.Weapons.Upgrades;
using UnityEngine;

namespace Code.HN.Tester
{
    public class UpgradeTester : MonoBehaviour
    {
        [SerializeField] private Weapon weapon;
        [SerializeField] private UpgradeSO upgrade;

        [ContextMenu("Test")]
        public void Test()
        {
            upgrade.Apply(weapon);
        }
    }
}