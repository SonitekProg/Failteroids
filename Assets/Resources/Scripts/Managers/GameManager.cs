using Failteroids;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using Unity.Mathematics;
using System.Linq;

namespace Failteroids
{
    public class GameManager : MonoBehaviour
    {
        #region Singleton Code
        private static GameManager instance;

        public static GameManager getInstance()
        {
            return instance;
        }

        void SetSingleton()
        {
            if (instance && instance != this)
                Destroy(gameObject);

            instance = this;
        }
        #endregion

        [Header("Game Entities")]
        [SerializeField] EnemySpawn[] enemySpawns;
        List<GameObject> enemySpawnPool = new List<GameObject>();

        [SerializeField] Transform[] spawnPositions;
        [SerializeField] GameObject PlayerPrefab;

        [Header("Game Variables")]
        [SerializeField] float enemySpawnRate = 0.5f;
        [SerializeField] int NukeMax;

        public Action OnGameStart;
        public Action OnGameOver;
        public bool isPlaying { get; private set; }

        public UIManager uiManager;
        public PickupManager PUpManager;
        public ScoreManager scoreManager;
        public NukeManager nukeManager;

        public Player player { get; private set; }
        private GameObject tempEnemy;
        private bool isEnemySpawning;

        private Weapon meleeWeapon = new Weapon("Melee", 8, 0);
        private Weapon exploderWeapon = new Weapon("Explode", 10, 0);
        private Weapon shooterWeapon = new Weapon("Shoot", 5, 4);
        private Weapon machineGunWeapon = new Weapon("Shoot", 1, 7);

        private void Awake()
        {
            SetSingleton();
            isPlaying = false;
            this.enemySpawnPool.Clear();
        }

        IEnumerator EnemySpawner()
        {
            while(isEnemySpawning)
            {
                yield return new WaitForSeconds(1 / enemySpawnRate);
                CreateEnemy();
            }
        }

        public void NotifyDeath(Enemy enemy)
        {
            PUpManager.SpawnPickup(enemy.transform.position);
        }

        void CreateEnemy()
        {
            if (enemySpawnPool.Count <= 0)
                throw new InvalidOperationException("Could not spawn any enemy: Spawn Pool list is empty.");

            int spawnEnemyIndex = UnityEngine.Random.Range(0, enemySpawnPool.Count);
            int spawnLocationIndex = UnityEngine.Random.Range(0, spawnPositions.Length);

            tempEnemy = Instantiate(enemySpawnPool[spawnEnemyIndex], spawnPositions[spawnLocationIndex]);

            if (tempEnemy.GetComponent<Melee>() != null)
            {
                Melee data = tempEnemy.GetComponent<Melee>();
                data.weapon = meleeWeapon;
                data.SetMeleeEnemy(1, 1);
            }
            else if (tempEnemy.GetComponent<Exploder>() != null)
            {
                Exploder data = tempEnemy.GetComponent<Exploder>();
                data.weapon = exploderWeapon;
                data.SetExploderEnemy(1, 2);
            }
            else if (tempEnemy.GetComponent<Shooter>() != null)
            {
                Shooter data = tempEnemy.GetComponent<Shooter>();
                data.weapon = shooterWeapon;
                data.SetShooterEnemy(4, 1);
            }
            else if (tempEnemy.GetComponent<MachineGun>() != null)
            {
                MachineGun data = tempEnemy.GetComponent<MachineGun>();
                data.weapon = machineGunWeapon;
                data.SetMachineGunEnemy(3, 2);
            }
            else
            {
                throw new MissingReferenceException("Could not identify Enemy Type.");
            }
        }

        public void StartGame()
        {
            player = Instantiate(PlayerPrefab, Vector2.zero, quaternion.identity).GetComponent<Player>();
            player.OnDeath += StopGame;
            isPlaying = true;
            OnGameStart?.Invoke();
            StartCoroutine(GameStarter());
        }

        IEnumerator GameStarter()
        {
            PopulateList();
            nukeManager.SetNukes(1);
            player.health.OnHealthUpdate(player.health.CurrentHealth);
            yield return new WaitForSeconds(2.0f);
            isEnemySpawning = true;
            StartCoroutine(EnemySpawner());
        }

        private void PopulateList()
        {
            enemySpawnPool.Clear();

            foreach (EnemySpawn e in enemySpawns)
            {
                for (int i = 0; i < e.spawnWeight; i++)
                {
                    enemySpawnPool.Add(e.enemy);
                }
            }
        }

        public void StopGame()
        {
            isEnemySpawning = false;
            scoreManager.SetHighScore();

            StartCoroutine(GameStopper());
        }

        IEnumerator GameStopper()
        {
            isEnemySpawning = false;
            yield return new WaitForSeconds(2.0f);
            isPlaying = false;

            foreach (Enemy item in FindObjectsByType(typeof(Enemy), FindObjectsSortMode.InstanceID))
            {
                Destroy(item.gameObject);
            }

            foreach (PickUp item in FindObjectsByType(typeof(PickUp), FindObjectsSortMode.InstanceID))
            {
                Destroy(item.gameObject);
            }

            uiManager.GameOver();
        }

        public void AddNuke()
        {
            if (isPlaying)
                nukeManager.AddNuke();
        }

        public void UseNuke(bool freeNuke)
        {
            if (isPlaying)
                nukeManager.UseNuke(freeNuke);
        }
    }
}