
using UnityEngine;
using TMPro;

namespace Simbott.Gameplay.Scoring
{
    public class ScoreManager : MonoBehaviour
    {
        [Header("Scoring Values")]
        [SerializeField] private int hitPoints = 100;
        [SerializeField] private int penetrationPoints = 50;
        [SerializeField] private int ricochetPoints = 75;
        [SerializeField] private int destructionPoints = 250;

        [Header("UI References")]
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text accuracyText;
        [SerializeField] private TMP_Text shotsText;

        private int totalScore;
        private int totalShots;
        private int successfulHits;

        public int TotalScore => totalScore;
        public int TotalShots => totalShots;
        public int SuccessfulHits => successfulHits;

        public float Accuracy =>
            totalShots > 0
                ? (float)successfulHits / totalShots * 100f
                : 0f;

        private void Start()
        {
            RefreshUI();
        }

        public void RegisterShot()
        {
            totalShots++;

            Debug.Log(
                "[SCORING DEBUG] Total Shots: " + totalShots
            );

            RefreshUI();
        }
        public void RegisterHit()
        {
            successfulHits++;
            AddPoints(hitPoints);
        }

        public void AddTargetHitPoints()
        {
            AddPoints(hitPoints);
        }
        public void RegisterPenetration()
        {
            AddPoints(penetrationPoints);
        }

        public void RegisterRicochet()
        {
            AddPoints(ricochetPoints);
        }

        public void RegisterDestruction()
        {
            AddPoints(destructionPoints);
        }

        private void AddPoints(int points)
        {
            totalScore += points;
            RefreshUI();

            Debug.Log(
                "[SCORE] +" + points +
                " | Total Score: " + totalScore
            );
        }

        private void RefreshUI()
        {
            if (scoreText != null)
                scoreText.text = "SCORE: " + totalScore;

            if (accuracyText != null)
                accuracyText.text =
                    "ACCURACY: " + Accuracy.ToString("F1") + "%";

            if (shotsText != null)
                shotsText.text =
                    "SHOTS: " + totalShots +
                    " | HITS: " + successfulHits;
        }

        public void ResetScore()
        {
            totalScore = 0;
            totalShots = 0;
            successfulHits = 0;

            RefreshUI();

            Debug.Log("[SCORE] Score reset.");
        }
    }
}
