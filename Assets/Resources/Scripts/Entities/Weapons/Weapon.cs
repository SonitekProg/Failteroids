using System;
using UnityEngine;

namespace Failteroids
{
    public class Weapon
    {
        private string nickName;
        public int Damage { get; private set; }
        private int bulletSpeed;
        
        public bool isAutofire
        {
            get;
            private set;
        }

        public Weapon(string nickName, int damage, int bulletSpeed, bool rapidfire = false)
        {
            this.nickName = nickName;
            this.Damage = damage;
            this.bulletSpeed = bulletSpeed;
            isAutofire = rapidfire;
        }
        public Weapon()
        {
            nickName = "General Name";
            Damage = 10;
            bulletSpeed = 1;
            isAutofire = false;
        }

        public void Shoot(Bullet bullet, PlayableObject player, string targetTag, Vector2 direction, float spreadAngle = 0, int timeToDie = 5)
        {
            Bullet tempBullet = GameObject.Instantiate(bullet, player.transform.position, player.transform.rotation);
            tempBullet.SetBullet(Damage, targetTag, direction, bulletSpeed);
            tempBullet.Rotate(spreadAngle);
            GameObject.Destroy(tempBullet.gameObject, timeToDie);
        }
    }
}