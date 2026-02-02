using System.Collections.Generic;
using UnityEngine;

namespace Failteroids
{
    [CreateAssetMenu(menuName = "Spawn Data")]
    public class SpawnerData : ScriptableObject
    {
        public EnemySpawn[] SpawnList;
    }
}