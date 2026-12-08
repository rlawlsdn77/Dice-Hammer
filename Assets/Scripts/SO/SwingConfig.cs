using UnityEngine;

// 스윙 · 판정 · 차지 수치 (기획서 4-1, 5 SwingConfig)
[CreateAssetMenu(fileName = "SwingConfig", menuName = "Scriptable Objects/SwingConfig")]
public class SwingConfig : ScriptableObject
{
    [Header("판정")]
    public float hitRange = 2.2f;              // 부채꼴 사거리 (m)
    public float hitAngle = 90f;               // 부채꼴 각도

    [Header("스윙")]
    public float baseSwingDuration = 0.32f;    // 선딜 0.08 · 판정 0.06 · 후딜 0.18
    public float inputBufferTime = 0.15f;      // 스윙 중 입력 버퍼 (대시 중이면 대시 끝까지)

    [Header("자동 조준")]
    public float aimAssistAngle = 70f;         // 앞쪽 ±각도
    public float aimAssistExtraRange = 0.8f;   // 사거리 안에 적이 없을 때 더 보는 거리

    [Header("차지 스윙 (Shift + 방향키)")]
    public float chargeTime = 0.6f;
    public float chargeMoveSpeedRate = 0.5f;
    public float chargeDamageRate = 2f;

    [Header("환호 스윙")]
    public float cheerChargeTime = 0.2f;
    public float cheerDamageRate = 3f;
    public float cheerShockwaveRadius = 4f;
    public float cheerShockwaveDamage = 30f;
}
