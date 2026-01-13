using UnityEngine;

namespace Failteroids
{
    public class NukePickUp : PickUp, IDamageable, IPickupable
    {
        public void GetDamaged(int damage)
        {
            base.OnPicked();

            GameManager.getInstance().UseNuke(true);
        }

        public int GetScore()
        {
            return 0;
        }

        public override void OnPicked()
        {
            base.OnPicked();

            GameManager.getInstance().AddNuke();
        }

        public void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                OnPicked();
            }
        }
    }
}