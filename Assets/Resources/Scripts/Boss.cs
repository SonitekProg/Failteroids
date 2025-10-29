using UnityEngine;

namespace Failteroids
{
    public class Boss : Enemy
    {
        public override void Attack()
        {
            Debug.Log("Boss Attacking!");
        }
    }
}