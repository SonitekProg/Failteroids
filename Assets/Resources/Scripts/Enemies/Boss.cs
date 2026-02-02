using UnityEngine;

namespace Failteroids
{
    public class Boss : Enemy
    {
        public override void Attack(Transform Target)
        {
            Debug.Log("Boss Attacking!");
        }
    }
}