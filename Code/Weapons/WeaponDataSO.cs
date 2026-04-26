using UnityEngine;

namespace Code.HN.Weapons
{
    [CreateAssetMenu(fileName = "Weapon data", menuName = "SO/Weapon/WeaponData", order = 0)]
    public class WeaponDataSO : ScriptableObject
    {
        public string weaponName;
        public string displayName;
        public Sprite icon;

        public float attackCooldown;
        public float skillCooldown;
        public int damage;
        public float knockbackForce;
        
        [TextArea] public string description;
        [TextArea] public string passiveDescription;
        [TextArea] public string activeSkillDescription;
    }
}