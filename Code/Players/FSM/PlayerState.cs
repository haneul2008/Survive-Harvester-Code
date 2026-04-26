using Blade.Entities;
using Blade.FSM;

namespace Code.HN.Players.FSM
{
    public abstract class PlayerState : EntityState
    {
        protected Player _player;
        protected PlayerMovement _movement;
        protected PlayerInputSo _input;
        protected EntityVisualRotator _visualRotator;
        
        public PlayerState(Entity entity, int animationHash) : base(entity, animationHash)
        {
            _player = entity as Player;
            _movement = _player.GetCompo<PlayerMovement>();
            _input = _player.GetCompo<PlayerInputSo>();
            _visualRotator = _player.GetCompo<EntityVisualRotator>();
        }

        public override void Enter()
        {
            base.Enter();

            _input.OnRollKeyPressed += HandleRollKeyPressed;
        }

        public override void Exit()
        {
            base.Exit();
            
            _input.OnRollKeyPressed -= HandleRollKeyPressed;
        }

        protected virtual void HandleRollKeyPressed()
        {
            if(_movement.CanRoll() == false) return;
            
            _player.ChangeState("ROLL");
        }
    }
}