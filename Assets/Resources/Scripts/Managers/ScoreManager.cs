using System;
using UnityEngine;
using UnityEngine.Events;

namespace Failteroids
{
    public class ScoreManager : MonoBehaviour
    {
        private float Timer = 0f;
        public int Score { 
            get 
            {
                return TimerScore + EnemyScore;

            } 
        }

        private int TimerScore;
        private int EnemyScore;
        public int HighScore { get; private set; }

        public Action<int> OnScoreUpdate;
        public UnityEvent OnHighScoreUpdated;
        public UnityEvent<int> OnHeatUpdate;

        int Heat;

        public string TimeText
        {
            get
            {
                int currTime = (int)(Timer * 10);
                return $"{currTime/10}.{currTime%10}";
            }
        }

        private void Start()
        {
            OnScoreUpdate += UpdateHighScore;
            OnScoreUpdate += UpdateHeat;
            HighScore = PlayerPrefs.GetInt("HighScore");
            OnHighScoreUpdated?.Invoke();
            GameManager.getInstance().OnGameStart += OnGameStart;
        }

        public void SetHighScore()
        {
            PlayerPrefs.SetInt("HighScore", HighScore);
        }

        private void OnGameStart()
        {
            EnemyScore = 0;
            Timer = 0;
            TimerScore = 0;
            OnScoreUpdate.Invoke(0);
        }

        void Update()
        {
            IncrementTime();
        }

        void IncrementTime()
        {
            if (GameManager.getInstance().isPlaying)
            {
                Timer += Time.deltaTime;
                if (TimerScore < (int)(Timer / 10))
                {
                    TimerScore++;
                    OnScoreUpdate?.Invoke(Score);
                }
            }
        }

        public void IncrementScore(int points)
        {
            EnemyScore += points;
            OnScoreUpdate?.Invoke(Score);
        }

        void UpdateHeat(int dummy)
        {
            if (Heat < (int)(Score / 100))
            {
                Heat++;
                OnHeatUpdate.Invoke(Heat);
            }
        }

        void UpdateHighScore(int dummy)
        {
            if (Score > HighScore)
            {
                HighScore = Score;
                OnHighScoreUpdated?.Invoke();
            }
        }
    }
}