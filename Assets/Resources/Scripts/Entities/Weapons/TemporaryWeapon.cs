using UnityEngine;

namespace Failteroids
{
    public class TemporaryWeapon : MonoBehaviour
    {
        float Timer = 0;
        [SerializeField] float Lifespan = 0;

        public Weapon weapon
        {
            get;
            private set;
        }

        void LateUpdate()
        {
            Timer += Time.deltaTime;
            GameManager.getInstance().uiManager.UpdatePowerUp(Timer, Lifespan);

            if(Timer >= Lifespan)
            {
                GameManager.getInstance().uiManager.UpdatePowerUp(1, 1);
                Destroy(this);
            }
        }

        public void Initialize(Weapon weapon, float lifespan)
        {
            this.weapon = weapon;
            Lifespan = lifespan;
        }

        public void Reset()
        {
            Timer = 0f;
        }
    }
}