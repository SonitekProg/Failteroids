using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace Failteroids
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] TMP_Text txtHealth, txtScore, txtTimer, txtHighScore, txtNukes;
        [SerializeField] Image PowerUpTimer;
        [SerializeField] GameObject startMenu, endMenu, GameUI;
        [SerializeField] GameObject[] PowerUpIcons;

        Player player;
        ScoreManager score;
        NukeManager nuke;

        private void Start()
        {
            score = GameManager.getInstance().scoreManager;
            nuke = GameManager.getInstance().nukeManager;
            GameManager.getInstance().OnGameStart += GameStarted;
        }

        void Update()
        {
            txtTimer.text = $"Time: {score.TimeText}";
        }

        public void GameStarted()
        {
            player = GameManager.getInstance().player;
            player.health.OnHealthUpdate += UpdateHealth;
            score.OnScoreUpdate += UpdateScore;
            nuke.OnNukeUpdate += UpdateNukes;
        }

        public void GameOver()
        {
            startMenu.SetActive(true);
            endMenu.SetActive(true);
            GameUI.SetActive(false);
            UpdateHighScore();
        }

        public void UpdateScore(int value)
        {
            txtScore.text = $"Score: {value}";
        }

        public void UpdateHealth(int value)
        {
            txtHealth.text = $"Health: {value}";
        }

        public void UpdateHighScore()
        {
            txtHighScore.SetText("High Score: " + score.HighScore.ToString());
        }

        public void UpdateNukes(string NukeText)
        {
            txtNukes.text = $"Nuke Count: {NukeText}";
        }

        public void UpdatePowerUp(float currentTime, float maxTime, PowerUpMode mode)
        {
            if (currentTime >= maxTime)
            {
                PowerUpTimer.fillAmount = 0;
                PowerUpIcons[(int)mode].SetActive(false);
                PowerUpTimer.gameObject.SetActive(false);
            }
            else
            {
                PowerUpTimer.gameObject.SetActive(true);
                PowerUpIcons[(int)mode].SetActive(true);
                PowerUpTimer.fillAmount = (maxTime - currentTime) / maxTime;
            }
        }
    }

    public enum PowerUpMode { Rapid, Shotgun };
}