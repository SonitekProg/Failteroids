using UnityEngine;
using System;

namespace Failteroids
{
    public class Health
    {
        public int CurrentHealth { get; private set; }
        private int MaxHealth;
        private int Regenerate;

        public Action<int> OnHealthUpdate;

        public void SetHealth(int value)
        {
            if (value > MaxHealth || value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), $"Valid range for health is between 0 and {MaxHealth}.");
            CurrentHealth = value;
        }

        public void Damage(int damage)
        {
            DeductHealth(damage);
        }

        public Health() { }
        
        public Health(int max, int regen, int current = 100)
        {
            MaxHealth = max;
            Regenerate = regen;
            CurrentHealth = current;

            OnHealthUpdate?.Invoke(CurrentHealth);
        }

        public void AddHealth(int health)
        {
            CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + health);
            OnHealthUpdate?.Invoke(CurrentHealth);
        }

        public void DeductHealth(int health)
        {
            CurrentHealth = Mathf.Max(0, CurrentHealth - health);
            OnHealthUpdate?.Invoke(CurrentHealth);
        }
    }
}