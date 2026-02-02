using UnityEngine;

namespace Failteroids
{
    public class TemporaryWeapon : MonoBehaviour
    {
        float Timer = 0;
        [SerializeField] float Lifespan = 0;
        [SerializeField] PowerUpMode Mode;
        public Weapon weapon;

        void LateUpdate()
        {
            Timer += Time.deltaTime;
            GameManager.getInstance().uiManager.UpdatePowerUp(Timer, Lifespan, Mode);

            if(Timer >= Lifespan)
            {
                GameManager.getInstance().uiManager.UpdatePowerUp(1, 1, Mode);
                Destroy(this);
            }
        }

        public void Initialize(Weapon weapon, float lifespan, PowerUpMode mode)
        {
            this.weapon = Instantiate(weapon);
            Lifespan = lifespan;
            Mode = mode;
        }

        public void Reset()
        {
            Timer = 0f;
        }
    }
}