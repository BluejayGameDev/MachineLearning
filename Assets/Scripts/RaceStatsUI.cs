using TMPro;
using UnityEngine;

public class RaceStatsUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RaceManager raceManager;
    [SerializeField] private PlatformerAgent ai;

    [Header("UI Text")]
    [SerializeField] private TMP_Text statsText;

    [Header("Debug Settings")]
    [SerializeField] private bool isDebugMode = true;

    [Header("Update Settings")]
    [SerializeField] private float updateInterval = 0.1f;

    private float updateTimer;

    private void Update()
    {
        updateTimer -= Time.deltaTime;
        if (updateTimer > 0f)
        {
            return;
        }

        updateTimer = updateInterval;
        UpdateStats();
    }

    private void UpdateStats()
    {
        if (raceManager == null || ai == null || statsText == null)
        {
            return;
        }

        if (!isDebugMode)
        {
            statsText.text = $"AI Wins: {raceManager.GetAIWins()} | Player Wins: {raceManager.GetPlayerWins()}";
            return;
        }

        float currentTime = raceManager.GetCurrentRaceTime();
        float bestTime = raceManager.GetBestAITime();
        string bestTimeText = float.IsInfinity(bestTime) ? "--" : $"{bestTime:F2}s";

        // This is the AI's episode step count.
        // It should reset when the episode resets.
        int trainingSteps = ai.StepCount;

        statsText.text =
            $"Lvl: {raceManager.GetCurrentLevel()} | " +
            $"Ep: {ai.currentEpisode} | " +
            $"Steps: {trainingSteps} | " +
            $"Att: {raceManager.GetAttempts()} | " +
            $"Reward: {ai.cumulativeReward:F3} | " +
            $"Wins (AI/P): {raceManager.GetAIWins()}/{raceManager.GetPlayerWins()} | " +
            $"Deaths (AI/P): {raceManager.GetAIDeaths()}/{raceManager.GetPlayerDeaths()} | " +
            $"Time: {currentTime:F2}s (Best: {bestTimeText})";
    }
}
