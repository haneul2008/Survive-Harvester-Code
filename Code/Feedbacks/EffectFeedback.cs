using Code.HN.Effects;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace HN.Code.Feedbacks
{
    public class EffectFeedback : Feedback
    {
        [SerializeField] private PoolItemSO item;
        [SerializeField] private bool changeStartRot;
        
        public override void PlayFeedback()
        {
            PoolingEffect effect = PoolManagerMono.Instance.Pop<PoolingEffect>(item);
            effect.PlayEffect(transform.position, 0, changeStartRot);
        }

        public override void StopFeedback()
        {
            
        }
    }
}