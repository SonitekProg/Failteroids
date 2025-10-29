using UnityEngine;

namespace Failteroids
{
    public class Weapon
    {
        private string nickName;
        private int damage;

        public Weapon(string _name, int _damage)
        {
            nickName = _name;
            damage = _damage;
        }
        public Weapon()
        {
            nickName = "General Name";
            damage = 10;
        }

        public void Shoot()
        {
            Debug.Log($"Shooting from {nickName}.");
        }
    }
}