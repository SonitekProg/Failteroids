using UnityEngine;

namespace Failteroids
{
    public class MachineGunPickup : WeaponPickUp, IPickupable
    {
        
        public void OnPicked(Player player)
        {
            base.OnPicked();

            player.GetTemporaryWeapon(weapon, WeaponDuration, Mode);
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