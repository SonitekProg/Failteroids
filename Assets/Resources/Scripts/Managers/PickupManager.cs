using Failteroids;
using UnityEngine;
using System.Collections.Generic;

namespace Failteroids
{
    public class PickupManager : MonoBehaviour
    {
        [SerializeField] PickUpSpawn[] spawns;
        [SerializeField] float HeatMultiplier = 0.9f;

        [Range(0, 1)] [SerializeField] float pickupProbability;

        List<PickUp> pickupPool = new();
        PickUp chosenPickUp;
        int Heat = 0;

        float ActualSpawnChance
        {
            get
            {
                float retVal = pickupProbability;

                for (int i = 0; i < Heat; i++)
                    retVal *= HeatMultiplier;

                return retVal;
            }
        }

        void Start()
        {
            GameManager.getInstance().scoreManager.OnHeatUpdate.AddListener(HeatUp);
            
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

            if (Random.Range(0.01f, 1.0f) < ActualSpawnChance)
            {
                chosenPickUp = pickupPool[Random.Range(0, pickupPool.Count)];
                Instantiate(chosenPickUp, position, Quaternion.identity);
            }
        }

        public void HeatUp(int newHeat)
        {
            Debug.Log($"Previous Heat Chance: {ActualSpawnChance}");
            Heat = newHeat;
            Debug.Log($"New Heat Chance: {ActualSpawnChance}");
        }
    }

    [System.Serializable]
    public struct PickUpSpawn
    {
        public PickUp pup;
        public int spawnWeight;
    }
}