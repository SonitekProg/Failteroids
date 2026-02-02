using System.Collections.Generic;
using UnityEngine;

namespace Failteroids
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] List<GameObject> SpawnPool = new();

        public void SetSpawns(EnemySpawn[] spawnsList)
        {
            SpawnPool.Clear();

            foreach (EnemySpawn spawn in spawnsList)
            {
                for (int i = 0; i < spawn.spawnWeight; i++)
                    SpawnPool.Add(spawn.enemy);
            }
        }

        public void SpawnEnemy()
        {
            int random = Random.Range(0, SpawnPool.Count);
            Instantiate(SpawnPool[random], transform);
        }
    }
}