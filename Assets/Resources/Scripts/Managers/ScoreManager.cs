using System;
using UnityEngine;
using UnityEngine.Events;

namespace Failteroids
{
    public class ScoreManager : MonoBehaviour
    {
        private float Timer = 0f, TenSecondsCheck = 0f;
        public int Score { get; private set; }
        public int HighScore { get; private set; }

        public Action<int> OnScoreUpdate;
        public UnityEvent OnHighScoreUpdated;

        private int CurrentScore
        {
            get { return Score + (int)(Timer / 10); }
        }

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
            Score = 0;
            Timer = 0;
            OnScoreUpdate.Invoke(0);
        }

        void Update()
        {
            if (GameManager.getInstance().isPlaying)
            {
                Timer += Time.deltaTime;
                TenSecondsCheck += Time.deltaTime;

                if (TenSecondsCheck > 10)
                { 
                    OnScoreUpdate?.Invoke(CurrentScore);
                    TenSecondsCheck = 0f;
                }
            }
        }

        public void IncrementScore(int points)
        {
            Score += points;
            OnScoreUpdate?.Invoke(CurrentScore);
            if (Score > HighScore)
            {
                HighScore = Score;
                OnHighScoreUpdated?.Invoke();
            }
        }
    }
}