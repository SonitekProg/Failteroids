using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Failteroids
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private TMP_Text txtHealth, txtScore, txtTimer, txtHighScore, txtNukes;
        [SerializeField] Image PowerUpTimer;
        [SerializeField] private GameObject startMenu, endMenu, GameUI;

        Player player;
        ScoreManager score;
        NukeManager nuke;

        private void Start()
        {
            score = GameManager.getInstance()?.scoreManager;
            nuke = GameManager.getInstance()?.nukeManager;
            GameManager.getInstance().OnGameStart += GameStarted;
        }

        void Update()
        {
            txtTimer.text = $"Time: {score.TimeText}";
        }

        public void GameStarted()
        {
            player = GameManager.getInstance()?.player;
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
            txtScore.text = $"Score: {value.ToString()}";
        }

        public void UpdateHealth(int value)
        {
            txtHealth.text = $"Health: {value.ToString()}";
        }

        public void UpdateHighScore()
        {
            txtHighScore.SetText("High Score: " + score.HighScore.ToString());
        }

        public void UpdateNukes(string NukeText)
        {
            txtNukes.text = $"Nuke Count: {NukeText}";
        }

        public void UpdatePowerUp(float currentTime, float maxTime)
        {
            if (currentTime >= maxTime)
            {
                PowerUpTimer.fillAmount = 0;
                PowerUpTimer.gameObject.SetActive(false);
            }
            else
            {
                PowerUpTimer.gameObject.SetActive(true);
                PowerUpTimer.fillAmount = (maxTime - currentTime) / maxTime;
            }
        }
    }
}