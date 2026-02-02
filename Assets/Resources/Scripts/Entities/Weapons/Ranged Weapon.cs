using UnityEngine;

namespace Failteroids
{
    [CreateAssetMenu(menuName = "Ranged Weapon")]
    public class RangedWeapon : Weapon
    {

        [SerializeField] Bullet BulletPrefab;
        [SerializeField] int BulletSpeed;
        [SerializeField] int Multishot;
        [SerializeField] float Spread = 0f;
        [SerializeField] float Lifespan;
        [field: SerializeField] public bool RapidFire { get; private set; }


        public bool Shoot(PlayableObject player, string targetTag, Vector2 direction)
        {
            if (AttackCD >= attackRate)
            {
                for (int i = 0; i < Multishot; i++)
                {
                    float angle = UnityEngine.Random.Range((-1f * Spread), Spread);
                    Bullet tempBullet = GameObject.Instantiate(BulletPrefab, player.transform.position, player.transform.rotation);
                    tempBullet.SetBullet(Damage, targetTag, direction, BulletSpeed);
                    tempBullet.Rotate(angle);
                    GameObject.Destroy(tempBullet.gameObject, Lifespan);
                }

                AttackCD = 0f;
                return true;
            }

            return false;
        }
    }
}