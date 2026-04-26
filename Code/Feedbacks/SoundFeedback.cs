using Ami.BroAudio;
using Code.Core.EventBus;
using Code.Core.GameEvents;
using Code.San232.AudioSystem;
using UnityEngine;

namespace HN.Code.Feedbacks
{
    public class SoundFeedback : Feedback
    {
        [SerializeField] private SoundID sound;
        
        public override void PlayFeedback()
        {
            Bus<PlaySoundEvent>.Raise(new PlaySoundEvent(sound));
        }

        public override void StopFeedback()
        {
        }
    }
}