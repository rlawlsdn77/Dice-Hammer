using UnityEngine;

// 관중 환호 게이지 · 피버 타임 수치.
[CreateAssetMenu(fileName = "CheerConfig", menuName = "Scriptable Objects/CheerConfig")]
public class CheerConfig : ScriptableObject
{
    [Header("환호 게이지 (가득 차면 피버 타임이 저절로 시작)")]
    public float maxCheer = 100f;
    public float killCheer = 1f;           // 적을 쓰러뜨릴 때마다
    public float pairCheer = 5f;           // 조합이 터질 때마다
    public float jackpotCheer = 20f;       // 잭팟이면 조합 몫에 더해서

    [Header("피버 타임 (그동안 게이지는 차지 않고 남은 시간만큼 줄어듦)")]
    public float feverDuration = 8f;            // 초
    public float feverSwingCooldown = 0.5f;     // 평소 스윙 쿨다운 대신 (스윙 전체 시간보다 길어야 함)
    public float feverDamageMultiplier = 1.5f;  // 해머 직접 피해(면 피해 · 2 연타)에만 곱함
}
