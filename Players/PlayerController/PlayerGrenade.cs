using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Players.PlayerController
{
    public class PlayerGrenade : NetworkBehaviour
    {
        [Header("Object References")] 
        [SerializeField] private Transform camView;
        [SerializeField] private Transform point;
        [SerializeField] private GameObject bullet;

        [Header("Force Settings")]
        [SerializeField] private float throwForce;
        [SerializeField] private float upForce;
    
        private void Update()
        {
            if (!isLocalPlayer) return;
            if (Keyboard.current.gKey.wasPressedThisFrame)
            {
                ThrowGrenade();
            }
        }

        private void ThrowGrenade()
        {
            var projectile = Instantiate(bullet, point.position, camView.rotation);
            NetworkServer.Spawn(projectile);

            var rb = projectile.GetComponent<Rigidbody>();
            var forceDirection = camView.transform.forward;

            if (Physics.Raycast(camView.position, camView.forward, out var recastHit,500f))
            {
                forceDirection = (recastHit.point - point.position).normalized;
            }

            var force = forceDirection * throwForce + transform.up * upForce;
        
            rb.AddForce(force, ForceMode.Impulse);
        }
    }
}
