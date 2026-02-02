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
        [SerializeField] GameObject PlayerPrefab;
        
        [Header("Managers")]
        public UIManager uiManager;
        public PickupManager PUpManager;
        public ScoreManager scoreManager;
        public NukeManager nukeManager;
        public SpawnManager spawnManager;

        [Header("Sounds")]
        [SerializeField] AudioClip[] GeneralSounds;
        AudioSource Music;

        public Action OnGameStart;
        public Action OnGameOver;
        public bool isPlaying { get; private set; }

        public Player player { get; private set; }

        private void Awake()
        {
            SetSingleton();
            isPlaying = false;
            Music = GetComponent<AudioSource>();
        }

        public void NotifyDeath(Enemy enemy)
        {
            PUpManager.SpawnPickup(enemy.transform.position);
        }

        public void StartGame()
        {
            player = Instantiate(PlayerPrefab, Vector2.zero, quaternion.identity).GetComponent<Player>();
            player.OnDeath += StopGame;
            isPlaying = true;
            OnGameStart?.Invoke();
            nukeManager.SetStartingNukes();
            player.health.OnHealthUpdate(player.health.CurrentHealth);
            Music.clip = GeneralSounds[UnityEngine.Random.Range(1, 3)];
            Music.Play();
            StartCoroutine(spawnManager.SpawnEnemies());
        }

        public void StopGame()
        {
            spawnManager.isEnemySpawning = false;
            scoreManager.SetHighScore();
            StartCoroutine(GameStopper());
        }

        IEnumerator GameStopper()
        {
            Music.Stop();
            yield return new WaitForSeconds(2.0f);
            
            Music.clip = GeneralSounds[0];
            Music.Play();
            isPlaying = false;
            CleanBoard();
            uiManager.GameOver();
        }

        void CleanBoard()
        {
            foreach (Enemy item in FindObjectsByType(typeof(Enemy), FindObjectsSortMode.InstanceID))
            {
                Destroy(item.gameObject);
            }

            foreach (PickUp item in FindObjectsByType(typeof(PickUp), FindObjectsSortMode.InstanceID))
            {
                Destroy(item.gameObject);
            }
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