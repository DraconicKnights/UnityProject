using Mirror;
using UnityEngine;

namespace Players.PlayerController
{
    public class PlayerController : NetworkBehaviour
    {
        [Header("Player Speed and Jump Force Values")]
        [SerializeField] private float playerSpeed;
        [SerializeField] private float sprintSpeed;
        [SerializeField] private float jumpForce;

        [Header("Player Ground Layer and Height")]
        [SerializeField] private LayerMask groundMask;
        [SerializeField] private float playerHeight;
        private bool _isGrounded;

        [Header("Player Gravity Control and Values")]
        [SerializeField] private float gravityMultiplier;
        private const float GRAVITY = 9.81f;
        private float _gravityVelocity;

        [Header("Player Camera Orientation")] 
        [SerializeField] private Transform orientation;
        [SerializeField] private GameObject playerObject;

        private PlayerHandler _playerHandler;
        private Rigidbody _rigidbody;
        private Animator _animator;
        private Vector2 _moveInput;
        
        private Vector3 _horizontalMovement;
        private float _verticalVelocity;
        
        private Rigidbody[] _ragdollRigidbodies;
        private PlayerState _playerState;
    
        private void Awake()
        {
            _playerHandler = GetComponent<PlayerHandler>();
            _rigidbody = GetComponent<Rigidbody>();
            _animator = GetComponent<Animator>();
            
            _ragdollRigidbodies = GetComponentsInChildren<Rigidbody>();
        }

        #region Client
    
        private void Start()
        {
            _rigidbody.freezeRotation = true;
            _playerHandler.OnMove += MovementAction;
            _playerHandler.OnMoveStopped += PlayerHandlerOnOnMoveStopped;
            _playerHandler.OnJump += JumpAction;
            
            _animator.enabled = true;
            _playerState = PlayerState.Idle;
            
        }

        private void Update()
        {
            if (!isLocalPlayer) return;
            GroundRaycast();
            GravityAction();
            
            playerObject.transform.rotation = orientation.rotation;
        }
    
        private void FixedUpdate()
        {
            if (!isLocalPlayer) return;
            PlayerMovement();
        }
    
        private void GroundRaycast()
        {
            _isGrounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.2f + 0.3f, groundMask);
        }

        /*private void PlayerStateCheck()
        {
            switch (_playerState)
            {
               case PlayerState.Idle:
                   break;
               case PlayerState.Walking:
                   _animator.Play("Player Walking");
                   break;
               case PlayerState.Ragdoll:
                   EnableRagdoll();
                   break;
            }
        }*/

        private void GravityAction()
        {
            if (_isGrounded)
            {
                _gravityVelocity = -0f; // A small negative value to keep the player grounded
            }
            else
            {
                _gravityVelocity -= GRAVITY * gravityMultiplier * Time.deltaTime;
            }
        }
    
    
        private void PlayerMovement()
        {
             // Calculate movement in the X and Z plane
            var move = orientation.forward * _moveInput.y + orientation.right * _moveInput.x;
            var moveDirection = move * (playerSpeed * Time.deltaTime);

            // Apply gravity and move player
            var verticalMovement = new Vector3(0, _gravityVelocity * Time.deltaTime, 0);
            _rigidbody.MovePosition(transform.position + moveDirection + verticalMovement);
        }
        
        private void MovementAction(Vector2 obj)
        {
            _moveInput = obj;
        }
        
        private void PlayerHandlerOnOnMoveStopped()
        {
            _moveInput = Vector2.zero;
        }
    
        private void JumpAction()
        {
            if (!isLocalPlayer) return;
            if (!IsGrounded()) return;
            _rigidbody.AddForce(0, jumpForce, 0, ForceMode.Impulse);
        }
        
        private void EnableRagdoll()
        {
            foreach (var rg in _ragdollRigidbodies)
            {
                rg.isKinematic = false;
            }

            _animator.enabled = false;
        }
    
        private bool IsGrounded() => _isGrounded;

        #endregion
        
        private enum PlayerState
        {
            Idle,
            Walking,
            Ragdoll
        }
    
    }
    
}
