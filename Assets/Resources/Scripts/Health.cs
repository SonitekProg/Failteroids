using UnityEngine;


namespace Failteroids
{
    public class Health
    {
        private int CurrentHealth;
        private int MaxHealth;

        public void Damage(int damage)
        {
            if (CurrentHealth > MaxHealth)
                CurrentHealth = Mathf.Clamp(CurrentHealth, 0, CurrentHealth);
            else
                CurrentHealth = Mathf.Clamp(CurrentHealth - damage, 0, MaxHealth);
        }

        public Health(int amount)
        {
            CurrentHealth = amount;
            MaxHealth = amount;
        }
    }
}