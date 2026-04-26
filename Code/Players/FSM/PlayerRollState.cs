using Blade.Entities;
using UnityEngine;

namespace Code.HN.Players.FSM
{
    public class PlayerRollState : PlayerState
    {
        private float _enterTime;
        
        public PlayerRollState(Entity entity, int animationHash) : base(entity, animationHash)
        {
        }

        public override void Enter()
        {
            base.Enter();
            
            _movement.StopImmediately();
            _visualRotator.SetEnable(false, true);

            Vector2 dir = _input.MouseWorldPos - (Vector2)_player.transform.position;
            
            _movement.Roll(dir.normalized);

            _enterTime = Time.time;
        }

        public override void Update()
        {
            base.Update();

            if (_enterTime + _movement.rollTime < Time.time)
            {
                _player.ChangeState("IDLE");
            }
        }

        protected override void HandleRollKeyPressed()
        {
        }
    }
}