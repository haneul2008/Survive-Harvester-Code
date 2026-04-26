using System.Collections;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.HN.Effects
{
    public class PoolingEffect : MonoBehaviour, IPoolable
    {
        [field: SerializeField] public PoolItemSO PoolItem { get; private set; }
        [SerializeField] private ParticleSystem particle;

        public ParticleSystem Particle => particle;
        public GameObject GameObject => gameObject;

        private WaitForSeconds _ws;
        private Pool _myPool;

        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
            _ws = new WaitForSeconds(particle.main.duration + 0.3f);
        }

        public void PlayEffect(Vector3 position, float angle, bool changeStartRot = false)
        {
            transform.position = position;
            if (changeStartRot)
            {
                ParticleSystem.MainModule main = particle.main;
                main.startRotation = angle;
            }
            else
                transform.eulerAngles = new Vector3(0, 0, angle);

            particle.Play();

            StartCoroutine(EffectCoroutine());
        }

        private IEnumerator EffectCoroutine()
        {
            yield return _ws;
            _myPool.Push(this);
        }

        public void ResetItem()
        {
            StopAllCoroutines();
            particle.Stop();
        }
    }
}