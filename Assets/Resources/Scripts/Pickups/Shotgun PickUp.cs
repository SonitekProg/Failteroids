using UnityEngine;

namespace Failteroids
{
    public class ShotgunPickUp : WeaponPickUp, IPickupable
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