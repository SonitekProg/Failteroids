using UnityEngine;

namespace Failteroids
{
    public class MachineGunPickup : WeaponPickUp, IPickupable
    {
        void Awake()
        {
            weapon = new("Machine Gun PowerUp", 1, 15, true);
        }

        public void OnPicked(Player player)
        {
            base.OnPicked();

            player.GetTemporaryWeapon(weapon, WeaponDuration);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                OnPicked(collision.gameObject.GetComponent<Player>());
            }    
        }
    }
}