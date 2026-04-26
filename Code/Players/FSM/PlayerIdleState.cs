using Blade.Entities;
using Code.HN.Extensions;
using UnityEngine;

namespace Code.HN.Players.FSM
{
    public class PlayerIdleState : PlayerState
    {
        public PlayerIdleState(Entity entity, int animationHash) : base(entity, animationHash)
        {
        }

        public override void Enter()
        {
            base.Enter();
            
            _movement.StopImmediately();
        }

        public override void Update()
        {
            base.Update();
            
            if(_input.MovementKey.IsApproximately(Vector2.zero) == false)
                _player.ChangeState("MOVE");
        }
    }
}