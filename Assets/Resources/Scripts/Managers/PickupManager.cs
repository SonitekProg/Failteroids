using Failteroids;
using UnityEngine;
using System.Collections.Generic;

namespace Failteroids
{
    public class PickupManager : MonoBehaviour
    {
        [SerializeField] PickUpSpawn[] spawns;
        
        [Range(0, 1)] [SerializeField] float pickupProbability;

        List<PickUp> pickupPool = new();
        PickUp chosenPickUp;

        void Start()
        {
            // Populate the Pool

            foreach(PickUpSpawn loc in spawns)
            {
                for(int i = 0; i < loc.spawnWeight; i++)
                {
                    pickupPool.Add(loc.pup);
                }
            }
        }

        public void SpawnPickup(Vector2 position)
        {
            if (pickupPool.Count <= 0)
                return;

            if (Random.Range(0.01f, 1.0f) < pickupProbability)
            {
                chosenPickUp = pickupPool[Random.Range(0, pickupPool.Count)];
                Instantiate(chosenPickUp, position, Quaternion.identity);
            }
        }
    }

    [System.Serializable]
    public struct PickUpSpawn
    {
        public PickUp pup;
        public int spawnWeight;
    }
}