// PaddleData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "NewPaddle", menuName = "Pickleball/Paddle Data")]
public class PaddleData : ScriptableObject
{
    [Header("Paddle Identity")]
    public string paddleName = "Starter Paddle";
    public Sprite paddleIcon;
    [TextArea] public string description;

    [Header("Stats (0 - 10)")]
    [Range(0, 10)] public int power = 5;
    [Range(0, 10)] public int doubler = 0;
    [Range(0, 10)] public int curve = 0;
    [Range(0, 10)] public int spin = 0;
    [Range(0, 10)] public int accuracy = 0;

    [Header("Visuals")]
    public Material paddleMaterial;   
    [Header("Unlock")]
    public bool unlockedByDefault = false;
    public string unlockCondition;

    public const float MinShotSpeed = 10f;
    public const float MaxShotSpeed = 28f;

    [Header("Shop")]
    public int price = 100;
    public Sprite shopPreviewImage; // optional hero image for shop UI

    public float GetShotSpeed()
    {
        float t = power / 10f;
        return Mathf.Lerp(MinShotSpeed, MaxShotSpeed, t);
    }
}