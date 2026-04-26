using DG.Tweening;
using GondrLib.ObjectPool.RunTime;
using TMPro;
using UnityEngine;
using IPoolable = GondrLib.ObjectPool.RunTime.IPoolable;

namespace Code.HN.ETC
{
    public class DamageText : MonoBehaviour, IPoolable
    {
        [field:SerializeField] public PoolItemSO PoolItem { get; private set; }
        public GameObject GameObject => gameObject;

        [SerializeField] private TMP_Text text;

        private Pool _myPool;
        private readonly float _yAmount = 1f;
        
        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
        }

        public void SetText(Vector3 pos, int damage)
        {
            transform.position = pos;
            text.SetText(damage.ToString());
            text.DOFade(1, 0);
            text.DOFade(0, 0.8f).OnComplete(() => _myPool.Push(this));
            transform.DOMoveY(transform.position.y + _yAmount, 0.5f);
        }

        public void ResetItem()
        {
            
        }
    }
}