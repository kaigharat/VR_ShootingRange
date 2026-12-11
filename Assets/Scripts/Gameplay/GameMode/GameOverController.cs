
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Simbott.Gameplay.Scoring;
using Simbott.Gameplay.Weapons;
using Simbott.Gameplay.Ballistics;

namespace Simbott.Gameplay.GameMode
{
    public class GameOverController : MonoBehaviour
    {
        [Header("Game References")]
        [SerializeField] private GameTimer gameTimer;
        [SerializeField] private ScoreManager scoreManager;

        [Header("Targets")]
        [SerializeField] private TargetRespawn[] targets;

        [Header("Projectile Management")]
        [SerializeField] private ProjectileSimulator projectileSimulator;

        [Header("Weapon")]
        [SerializeField] private WeaponController weaponController;

        [Header("Game Over UI")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TMP_Text finalScoreText;
        [SerializeField] private TMP_Text finalShotsText;
        [SerializeField] private TMP_Text finalHitsText;
        [SerializeField] private TMP_Text finalAccuracyText;
        [SerializeField] private Button restartButton;

        private void OnEnable()
        {
            if (gameTimer != null)
                gameTimer.TimerEnded += ShowResults;

            if (restartButton != null)
                restartButton.onClick.AddListener(RestartGame);
        }

        private void OnDisable()
        {
            if (gameTimer != null)
                gameTimer.TimerEnded -= ShowResults;

            if (restartButton != null)
                restartButton.onClick.RemoveListener(RestartGame);
        }

        private void Start()
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);
        }

        private void ShowResults()
        {
            if (weaponController != null)
                weaponController.SetCanFire(false);

            if (projectileSimulator != null)
                projectileSimulator.ClearAllProjectiles();

            if (scoreManager == null)
            {
                Debug.LogError(
                    "[GAME OVER] ScoreManager is not assigned.",
                    this
                );
                return;
            }

            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            if (finalScoreText != null)
                finalScoreText.text =
                    "FINAL SCORE: " + scoreManager.TotalScore;

            if (finalShotsText != null)
                finalShotsText.text =
                    "SHOTS: " + scoreManager.TotalShots;

            if (finalHitsText != null)
                finalHitsText.text =
                    "HITS: " + scoreManager.SuccessfulHits;

            if (finalAccuracyText != null)
                finalAccuracyText.text =
                    "ACCURACY: " +
                    scoreManager.Accuracy.ToString("F1") + "%";

            Debug.Log("[GAME OVER] Final results displayed.");
        }

        public void RestartGame()
        {
            Debug.Log("[GAME] Restarting challenge...");

            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            if (projectileSimulator != null)
                projectileSimulator.ClearAllProjectiles();

            if (scoreManager != null)
                scoreManager.ResetScore();

            if (weaponController != null)
                weaponController.ResetWeapon();

            foreach (TargetRespawn target in targets)
            {
                if (target != null)
                    target.ResetForNewRound();
            }

            if (gameTimer != null)
                gameTimer.StartTimer();

            Debug.Log("[GAME] New challenge started!");
        }
    }
}
