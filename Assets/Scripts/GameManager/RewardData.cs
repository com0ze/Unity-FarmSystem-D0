using UnityEngine;

//아이템 종류
public enum RewardType
{
    Weapon,
    Health,
    Damage
}

// Project 창에서 우클릭 > Create > Game/Reward Data 메뉴를 생성합니다.
[CreateAssetMenu(fileName = "NewReward", menuName = "Game/Reward Data")]
public class RewardData : ScriptableObject
{
    [Header("보상 정보")]
    public RewardType type;       // 이 보상의 종류 (무기, 체력, 데미지)
    public string displayName;    // UI에 표시될 이름 (예: "의자", "최대 체력 증가")
    public Sprite icon;           // UI에 표시될 이미지

    [Header("보상 값")]
    [Tooltip("보상 타입이 'Weapon'일 때만 사용됩니다.")]
    public WeaponID weaponID;     // 이 보상을 선택하면 얻게 될 무기 ID

    [Tooltip("보상 타입이 'Health'나 'Damage'일 때 사용됩니다.")]
    public float value;            // 증가할 체력 값(예: 25) 또는 데미지 배율(예: 0.2)
}