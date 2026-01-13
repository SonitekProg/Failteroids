using UnityEngine;

namespace Failteroids
{
    public class PlayerInput : MonoBehaviour
    {
        Player player;

        private Vector2 GetAxis
        {
            get
            {
                return new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            }
        }

        private Vector3 MousePosition
        {
            get
            {
                return Input.mousePosition;
            }
        }

        private bool ShootClick
        {
            get
            {
                return Input.GetMouseButtonDown(0);
            }
        }

        private bool ShootHold
        {
            get
            {
                return Input.GetMouseButton(0);
            }
        }

        private bool NukePress
        {
            get
            {
                return Input.GetButtonDown("Nuke");
            }
        }

        private void Start()
        {
            player = GetComponent<Player>();
        }

        private void Update()
        {
            if (ShootClick)
            {
                player.Shoot();
            }
            else if (ShootHold && player.isAutofire)
            {
                player.Shoot();
            }
            
            if (NukePress)
            {
                GameManager.getInstance().UseNuke(false);
            }
        }

        private void FixedUpdate()
        {
            player.Move(GetAxis, MousePosition);
        }
    }
}