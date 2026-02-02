using UnityEngine;

namespace Failteroids
{
    [CreateAssetMenu(menuName = "Melee Weapon")]
    public class MeleeWeapon : Weapon
    {
        [field: SerializeField] public float MeleeRadius { get; private set; }

        public bool Attack(PlayableObject player, Transform Target)
        {
            if (AttackCD >= attackRate)
            {
                AttackCD = 0f;

                if (Vector2.Distance(Target.position, player.transform.position) <= MeleeRadius)
                    Target.gameObject.GetComponent<IDamageable>()?.GetDamaged(Damage);

                return true;
            }

            return false;
        }
    }
}