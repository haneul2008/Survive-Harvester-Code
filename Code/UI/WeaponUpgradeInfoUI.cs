using GondrLib.ObjectPool.RunTime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code.HN.UI
{
    public class WeaponUpgradeInfoUI : MonoBehaviour, IPoolable
    {
        [field:SerializeField] public PoolItemSO PoolItem { get; private set; }
        public GameObject GameObject => gameObject;
        
        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI desc;

        private Pool _myPool;
        
        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
        }
        
        public void SetUI(Sprite iconSprite, string description)
        {
            icon.sprite = iconSprite;
            desc.SetText(description);
        }

        public void GoToPool()
        {
            _myPool.Push(this);
        }

        public void ResetItem()
        {
        }
    }
}