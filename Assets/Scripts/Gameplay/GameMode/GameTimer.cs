
using UnityEngine;
using TMPro;
using System;

namespace Simbott.Gameplay.GameMode
{
    public class GameTimer : MonoBehaviour
    {
        [Header("Timer Configuration")]
        [SerializeField] private float challengeDuration = 60f;

        [Header("UI References")]
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private GameObject gameOverPanel;

        private float timeRemaining;
        private bool isRunning;
        private bool hasEnded;

        public float TimeRemaining => timeRemaining;
        public bool IsRunning => isRunning;
        public bool HasEnded => hasEnded;

        public event Action TimerEnded;

        private void Start()
        {
            timeRemaining = challengeDuration;
            isRunning = true;
            hasEnded = false;

            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            UpdateTimerUI();
        }

        private void Update()
        {
            if (!isRunning || hasEnded)
                return;

            timeRemaining -= Time.deltaTime;

            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                EndGame();
            }

            UpdateTimerUI();
        }

        private void UpdateTimerUI()
        {
            if (timerText == null)
                return;

            int minutes = Mathf.FloorToInt(
                timeRemaining / 60f
            );

            int seconds = Mathf.FloorToInt(
                timeRemaining % 60f
            );

            timerText.text =
                minutes.ToString("00") + ":" +
                seconds.ToString("00");
        }

        private void EndGame()
        {
            isRunning = false;
            hasEnded = true;

            Debug.Log("[GAME] TIME UP! Challenge completed.");

            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            TimerEnded?.Invoke();
        }

        public void StartTimer()
        {
            timeRemaining = challengeDuration;
            hasEnded = false;
            isRunning = true;

            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            UpdateTimerUI();
        }

        public void PauseTimer()
        {
            isRunning = false;
        }

        public void ResumeTimer()
        {
            if (!hasEnded)
                isRunning = true;
        }
    }
}
