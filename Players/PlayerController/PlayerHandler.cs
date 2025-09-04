using System;
using Mirror;
using UnityEngine;

namespace Players.PlayerController
{
    public class PlayerHandler : NetworkBehaviour
    {
        private PlayerInputActions _playerInputActions;
        public event Action<Vector2> OnMove;
        public event Action OnMoveStopped;
        public event Action OnJump;

        private void Awake()
        {
            _playerInputActions = new PlayerInputActions();
        }

        private void OnEnable()
        {
            _playerInputActions.Enable();
            _playerInputActions.Player.Movement.performed += ctx => OnMove?.Invoke(ctx.ReadValue<Vector2>());
            _playerInputActions.Player.Movement.canceled += _ => OnMoveStopped?.Invoke();
            _playerInputActions.Player.Jump.performed += _ => OnJump.Invoke();
        }

        private void OnDisable()
        {
            if (_playerInputActions == null) return;
            _playerInputActions.Player.Movement.performed += ctx => OnMove?.Invoke(ctx.ReadValue<Vector2>());
            _playerInputActions.Player.Movement.canceled += _ => OnMoveStopped?.Invoke();
            _playerInputActions.Player.Jump.performed += _ => OnJump.Invoke();
            _playerInputActions.Enable();
        }

        public void DisableInputActions()
        {
            _playerInputActions.Disable();
        }

        public void EnableInputActions()
        {
            _playerInputActions.Enable();
        }
    }
}