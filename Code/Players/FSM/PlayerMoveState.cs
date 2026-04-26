using Blade.Entities;
using Code.HN.Extensions;
using UnityEngine;

namespace Code.HN.Players.FSM
{
    public class PlayerMoveState : PlayerState
    {
        public PlayerMoveState(Entity entity, int animationHash) : base(entity, animationHash)
        {
        }

        public override void Enter()
        {
            base.Enter();
            
            _movement.StopImmediately();
            _visualRotator.SetEnable(true);
        }

        public override void Update()
        {
            base.Update();

            if (_input.MovementKey.IsApproximately(Vector2.zero))
            {
                _player.ChangeState("IDLE");
                return;
            }
            
            _movement.MoveTo(_input.MovementKey.normalized);
        }

        public override void Exit()
        {
            base.Exit();
            
            _visualRotator.SetEnable(false);
        }
    }
}