using System;
using UnityEngine;

namespace Failteroids
{
    public abstract class Weapon : ScriptableObject
    {
        [field: SerializeField] public int Damage { get; private set; }
        [SerializeField] protected string nickName;

        protected float AttackCD { get; set; }
        [SerializeField] protected float attackRate = 1;

        public bool CanAttack
        {
            get { return AttackCD >= attackRate; }
        }

        public void UpdateCooldown()
        {
            AttackCD += Time.deltaTime;
        }
    }
}