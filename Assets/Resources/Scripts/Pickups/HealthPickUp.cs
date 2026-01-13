using UnityEngine;

namespace Failteroids
{
    public class HealthPickUp : PickUp, IDamageable, IPickupable
    {
        [SerializeField] int healthMin, healthMax;

        public override void OnPicked()
        {
            base.OnPicked();
            int health = Random.Range(healthMin, healthMax);

            Player player = GameManager.getInstance().player;
            player.health.AddHealth(health);

            Debug.Log("Added health to player.");
        }

        public void GetDamaged(int damage)
        {
            OnPicked();
        }

        public int GetScore()
        {
            return 0;
        }

        public void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
                OnPicked();
        }
    }
}