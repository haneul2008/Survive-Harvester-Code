using Blade.Entities;
using Blade.FSM;
using Code.Core.EventBus;
using Code.Core.GameEvents;
using Code.GondrLib.Entities;
using Code.HN.Events;
using Code.HN.Weapons;
using DG.Tweening;
using GondrLib.Dependencies;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Code.HN.Players
{
    [Provide]
    public class Player : Entity, IDependencyProvider
    {
        public bool CanFlip { get; set; } = true;
        
        [SerializeField] private StateSO[] states;
        [SerializeField] private PlayerInputSo playerInput;

        private FlipHelper _flipHelper;
        
        protected override void Awake()
        {
            base.Awake();

            _stateMachine = new EntityStateMachine(this, states);
            _flipHelper = GetCompo<FlipHelper>();
        }

        private void Start()
        {
            _stateMachine.ChangeState("IDLE");
        }

        protected override void AddComponents()
        {
            base.AddComponents();
            
            _components.Add(playerInput.GetType(), playerInput);
        }

        [ContextMenu("Print Current State")]
        public void PrintState()
        {
            print(_stateMachine.CurrentState);
        }

        private void Update()
        {
            _stateMachine.UpdateStateMachine();
            Flip();
        }

        private void Flip()
        {
            if(CanFlip == false) return;
            _flipHelper.SetFlip(playerInput.MouseWorldPos.x > transform.position.x, true);
        }

        public override void ChangeState(string stateName)
        {
            _stateMachine.ChangeState(stateName);
        }

        protected override void SetDead(bool isDead)
        {
            base.SetDead(isDead);

            _stateMachine.CanStateChangeable = !isDead;
            GetCompo<Movement>().StopImmediately();

            if (isDead)
            {
                gameObject.SetActive(false);

                DOVirtual.DelayedCall(0.7f, () =>
                {
                    Bus<SceneChangeEvent>.Raise(new SceneChangeEvent("GameOverScene"));
                });
            }
        }
    }
}
