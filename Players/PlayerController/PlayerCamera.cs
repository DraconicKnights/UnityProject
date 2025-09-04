using Cinemachine;
using Mirror;
using Players.PlayerUI;
using UnityEngine;
using Utils.Console;

namespace Players.PlayerController
{
    public class PlayerCamera : NetworkBehaviour
    {
        [Header("Player Camera Controls")] 
        [SerializeField] private CinemachineVirtualCamera playerCam;
        [SerializeField] private float sensX;
        [SerializeField] private float sensY;
        [SerializeField] private Transform orientation;
    
        private float _xRotation;
        private float _yRotation;
    
        [Header("Player Menu UI")]
        [SerializeField] private GameObject playerMenuUI;
        private bool _mouseMenuLock;

        private PlayerHandler _playerHandler;

        #region Client

        private void Awake()
        {
            _playerHandler = GetComponentInParent<PlayerHandler>();
        }

        private void Start()
        {
            playerCam.Priority = isLocalPlayer ? 2 : 1;
        
            if (!isLocalPlayer) return;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            if (!isLocalPlayer) return;

            MouseAction();
            MenuTrigger();
        }
    
        private void MouseAction()
        {
            if (_mouseMenuLock) return;
            var mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
            var mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

            _yRotation += mouseX;
            _xRotation -= mouseY;

            _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);
        
            transform.rotation = Quaternion.Euler(_xRotation, _yRotation, 0);
            orientation.rotation = Quaternion.Euler(0, _yRotation, 0);
        }
    
        private void MenuTrigger()
        {
            if (ClientConsoleHandler.Instance.IsActive || PlayerMenuUI.Instance.IsActive)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                _playerHandler.DisableInputActions();
                _mouseMenuLock = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                _playerHandler.EnableInputActions();
                _mouseMenuLock = false;
            }
        }

        #endregion
    
    }
}
