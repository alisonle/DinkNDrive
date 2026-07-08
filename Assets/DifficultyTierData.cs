using UnityEngine;

public enum DifficultyTier
{
    Local = 0,
    Regional = 1,
    State = 2,
    Country = 3,
    World = 4,
    Champion = 5
}

[CreateAssetMenu(fileName = "NewDifficultyTier", menuName = "Pickleball/Difficulty Tier")]
public class DifficultyTierData : ScriptableObject
{
    [Header("Identity")]
    public DifficultyTier tier = DifficultyTier.Local;
    public string displayName = "Local";

    [Header("Reward")]
    public int coinReward = 100;

    [Header("Bot Smarts")]
    [Tooltip("Probability the AI commits to swinging when the ball is in range.")]
    [Range(0f, 1f)] public float returnChance = 0.5f;

    [Tooltip("How tightly it places the shot. 1 = lands exactly on aim, 0 = wide scatter.")]
    [Range(0f, 1f)] public float accuracy = 0.5f;

    [Header("Bot Speed")]
    [Tooltip("Movement speed used to chase the ball.")]
    public float moveSpeed = 4f;

    [Tooltip("Seconds between swings - lower = faster reaction.")]
    public float hitCooldown = 0.9f;

    [Tooltip("Speed multiplier applied to the AI's outgoing shot.")]
    public float shotSpeed = 7f;

    [Header("Bot Placement")]
    [Tooltip("0 = aims at center of player court. 1 = aims at the corner farthest from the player.")]
    [Range(0f, 1f)] public float placementSkill = 0.1f;
}