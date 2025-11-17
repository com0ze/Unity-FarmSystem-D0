using UnityEngine;

//아이템 종류
public enum RewardType
{
    Weapon,
    Health,
    Damage
}

[CreateAssetMenu(fileName = "NewReward", menuName = "Game/Reward Data")]
public class RewardData : ScriptableObject
{
    [Header("보상 정보")]
    public RewardType type;
    public string displayName;
    public Sprite icon;

    [Header("보상 값")]
    [Tooltip("보상 타입이 'Weapon'일 때만 사용됩니다.")]
    public WeaponID weaponID;

    [Tooltip("보상 타입이 'Health'나 'Damage'일 때 사용됩니다.")]
    public float value;
}