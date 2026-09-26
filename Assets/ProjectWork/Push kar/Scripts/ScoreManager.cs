using System;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public const float MinimumMultiplier = 0.5f;
    public const float MaximumMultiplier = 2f;

    public int Score { get; private set; }
    public float Multiplier { get; private set; } = 1f;

    public event Action<int> OnScoreChanged;
    public event Action<float> OnMultiplierChanged;

    private readonly HashSet<int> awardedEnemies = new HashSet<int>();
    private readonly Dictionary<int, float> lastHitBySource = new Dictionary<int, float>();
    private double exactScore;
    private bool runFinished;
    private bool encounterActive;
    private bool roomDamaged;
    private float hitMultiplierThisEncounter;
    private bool floorActive;
    private bool shopOpen;
    private float floorSeconds;
    private float floorTargetSeconds;
    private float nextLatePenaltyAt;
    private int latePenaltiesApplied;
    private RoomNavigator floorNavigator;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        if (!floorActive || runFinished || shopOpen || Time.timeScale <= 0f
            || (floorNavigator != null && floorNavigator.IsTransitioning))
            return;

        floorSeconds += Time.deltaTime;
        while (latePenaltiesApplied < 10 && floorSeconds >= nextLatePenaltyAt)
        {
            RemoveScore(40);
            latePenaltiesApplied++;
            nextLatePenaltyAt += 20f;
        }
    }

    // Positive awards use the multiplier at the instant they are earned.
    public void AddScore(int amount)
    {
        if (amount < 0)
        {
            Debug.LogWarning("AddScore requires a non-negative amount.");
            return;
        }

        if (runFinished || amount == 0)
            return;

        exactScore += amount * (double)Multiplier;
        PublishScore();
    }

    // Penalties stay flat, so a good multiplier does not double a death penalty.
    public void RemoveScore(int amount)
    {
        if (amount < 0)
        {
            Debug.LogWarning("RemoveScore requires a non-negative amount.");
            return;
        }

        if (runFinished || amount == 0)
            return;

        exactScore = Math.Max(0d, exactScore - amount);
        PublishScore();
    }

    public void AddMultiplier(float amount)
    {
        if (amount < 0f)
        {
            Debug.LogWarning("AddMultiplier requires a non-negative amount.");
            return;
        }

        ChangeMultiplier(amount);
    }

    public void RemoveMultiplier(float amount)
    {
        if (amount < 0f)
        {
            Debug.LogWarning("RemoveMultiplier requires a non-negative amount.");
            return;
        }

        ChangeMultiplier(-amount);
    }

    private void ChangeMultiplier(float delta)
    {
        if (runFinished || delta == 0f)
            return;

        float next = Mathf.Clamp(Multiplier + delta, MinimumMultiplier, MaximumMultiplier);
        if (Mathf.Approximately(next, Multiplier))
            return;

        Multiplier = next;
        OnMultiplierChanged?.Invoke(Multiplier);
    }

    public void BeginFloor(int floorNumber, RoomNavigator navigator)
    {
        if (runFinished)
            return;

        floorNavigator = navigator;
        floorActive = true;
        floorSeconds = 0f;
        floorTargetSeconds = floorNumber == 2 ? 210f : 150f;
        nextLatePenaltyAt = floorTargetSeconds + 20f;
        latePenaltiesApplied = 0;
        shopOpen = false;
    }

    public void EndFloor(bool completed)
    {
        if (!floorActive || runFinished)
            return;

        floorActive = false;
        floorNavigator = null;
        shopOpen = false;
        if (completed && floorSeconds < floorTargetSeconds)
        {
            int intervalsSaved = Mathf.FloorToInt((floorTargetSeconds - floorSeconds) / 10f);
            AddScore(Mathf.Min(intervalsSaved * 10, 120));
        }
    }

    public void SetShopOpen(bool open)
    {
        shopOpen = open;
    }

    public void BeginEncounter()
    {
        encounterActive = true;
        roomDamaged = false;
        hitMultiplierThisEncounter = 0f;
    }

    public void CompleteRoom()
    {
        if (!encounterActive || runFinished)
            return;

        if (!roomDamaged)
            AddMultiplier(0.03f);

        AddScore(20);
        encounterActive = false;
    }

    public void RegisterSuccessfulHit()
    {
        if (!encounterActive || runFinished || hitMultiplierThisEncounter >= 0.025f)
            return;

        hitMultiplierThisEncounter += 0.005f;
        AddMultiplier(0.005f);
    }

    // Continuous contact is one hit until it breaks for at least a quarter-second.
    public void RegisterPlayerHit(UnityEngine.Object source, bool continuous = false)
    {
        if (runFinished)
            return;

        int sourceId = source != null ? source.GetInstanceID() : 0;
        float now = Time.unscaledTime;
        if (lastHitBySource.TryGetValue(sourceId, out float previous)
            && now - previous < 0.25f)
        {
            if (continuous)
                lastHitBySource[sourceId] = now;
            return;
        }

        lastHitBySource[sourceId] = now;
        roomDamaged = true;
        RemoveMultiplier(0.03f);
    }

    public void RegisterEffectiveBuffUse(ActiveBuff activeBuff)
    {
        if (activeBuff == null || activeBuff.ScoreAwarded || runFinished)
            return;

        activeBuff.ScoreAwarded = true;
        AddMultiplier(0.04f);
    }

    public void RegisterEffectiveConsumableUse()
    {
        AddMultiplier(0.02f);
    }

    public void AwardEnemyKill(IEnemyHealth enemy)
    {
        if (enemy == null || runFinished)
            return;

        MonoBehaviour behaviour = enemy as MonoBehaviour;
        if (behaviour == null || !awardedEnemies.Add(behaviour.GetInstanceID()))
            return;

        int points = 0;
        if (enemy is CatBotScript) points = 20;
        else if (enemy is NeckoBot) points = 30;
        else if (enemy is TurretScript) points = 35;
        else if (enemy is DroneScript) points = 25;
        else if (enemy is Drone2Script) points = 45;
        else if (enemy is SpiderScript) points = 60;
        else if (enemy is Boss1Script) points = 500;
        else if (enemy is Boss2Script) points = 700;

        AddScore(points);
    }

    public void FinishRun(bool won, PlayerScript player)
    {
        if (runFinished)
            return;

        EndFloor(false);
        if (!won)
            RemoveScore(400);

        if (player != null)
        {
            int permanentBuffs = player.buffManager != null
                ? player.buffManager.GetPermanentBuffs().Count : 0;
            float healthFraction = player.healthScript != null
                ? player.healthScript.HealthFraction : 0f;
            AddScore(Mathf.Min(80, permanentBuffs * 20
                + Mathf.RoundToInt(20f * healthFraction)));
        }

        runFinished = true;
    }

    public void ResetScore()
    {
        exactScore = 0d;
        Score = 0;
        Multiplier = 1f;
        runFinished = false;
        encounterActive = false;
        roomDamaged = false;
        hitMultiplierThisEncounter = 0f;
        floorActive = false;
        floorNavigator = null;
        shopOpen = false;
        awardedEnemies.Clear();
        lastHitBySource.Clear();
        OnScoreChanged?.Invoke(Score);
        OnMultiplierChanged?.Invoke(Multiplier);
    }

    public int GetScore()
    {
        return Score;
    }

    private void PublishScore()
    {
        Score = (int)Math.Min(int.MaxValue,
            Math.Round(exactScore, MidpointRounding.AwayFromZero));
        OnScoreChanged?.Invoke(Score);
    }
}
