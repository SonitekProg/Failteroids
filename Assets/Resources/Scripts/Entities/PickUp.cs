using UnityEngine;

namespace Failteroids
{
    public class PickUp : MonoBehaviour
    {
        [SerializeField] float AvailableDuration = 10f;
        float Timer = 0f;

        public virtual void OnPicked()
        {
            Destroy(gameObject);
        }

        void Update()
        {
            Timer += Time.deltaTime;

            if (Timer > AvailableDuration)
                Destroy(gameObject);
        }
    }
}