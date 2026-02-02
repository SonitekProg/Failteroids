using UnityEngine;

namespace Failteroids
{
    public class WeaponPickUp : PickUp, IPickupable
    {
        [SerializeField] protected int WeaponDuration = 5;
        [SerializeField] protected PowerUpMode Mode;
        public Weapon weapon;

        public override void OnPicked()
        {
            base.OnPicked();
            Debug.Log($"Weapon added to player for duration: {WeaponDuration}");
        }
    }
}