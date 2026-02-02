using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Failteroids
{
    public class SpawnManager : MonoBehaviour
    {
        [field: SerializeField] public int Heat { get; private set; }
        [SerializeField] float minSpawnX = -15f, minSpawnY = -15f, maxSpawnX = 15f, maxSpawnY = 15f;
        [SerializeField] float spawnRate = 0.5f;
        [SerializeField] float HeatMultiplier = 1.2f;
        
        [SerializeField] GameObject SpawnerPrefab;
        [SerializeField] SpawnerData[] Data;

        [SerializeField] int StartingSpawners = 3;
        [SerializeField] float FirstSpawnDelay = 2f;

        float Timer;
        List<EnemySpawner> Spawners = new();

        [HideInInspector] public bool isEnemySpawning;

        void Start()
        {
            GameManager.getInstance().scoreManager.OnHeatUpdate.AddListener(HeatUp);
        }

        private Vector3 RandomPosition
        {
            get
            {
                Vector3 retVal = Vector3.zero;
                retVal.x = Random.Range(minSpawnX, maxSpawnX);
                retVal.y = Random.Range(minSpawnY, maxSpawnY);
                return retVal;
            }
        }

        private EnemySpawn[] CurrentSpawn
        {
            get
            {
                if (Heat >= Data.Length)
                {
                    return Data[^1].SpawnList;
                }
                else
                {
                    return Data[Heat].SpawnList;
                }
            }
        }

        private float RealSpawnRate
        {
            get
            {
                float retVal = spawnRate;

                for (int i = 0; i < Heat; i++)
                    retVal *= HeatMultiplier;

                return (1 / retVal);
            }
        }

        public void AddSpawner()
        {
            foreach (EnemySpawner spawner in Spawners)
            {
                spawner.transform.position = RandomPosition;
            }

            Spawners.Add(Instantiate(SpawnerPrefab).GetComponent<EnemySpawner>());
            Spawners[^1].transform.position = RandomPosition;
        }

        public void HeatUp(int newHeat)
        {
            Heat = newHeat;
            if (Spawners.Count < (Heat / 2) + 3)
            {
                AddSpawner();
            }

            foreach (EnemySpawner spawner in Spawners)
            {
                spawner.SetSpawns(CurrentSpawn);
            }
        }

        public IEnumerator SpawnEnemies()
        {
            while (Spawners.Count < StartingSpawners)
                AddSpawner();

            HeatUp(0);

            yield return new WaitForSeconds(FirstSpawnDelay);
            isEnemySpawning = true;
            while (isEnemySpawning)
            {
                yield return new WaitForSeconds(RealSpawnRate);
                int random = Random.Range(0, Spawners.Count);
                Spawners[random].SpawnEnemy();
            }

            foreach (EnemySpawner spawner in Spawners)
            {
                Destroy(spawner);
            }
            Spawners.Clear();
        }
    }
}
