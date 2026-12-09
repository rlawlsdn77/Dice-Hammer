using UnityEngine;

// 스윙 · 판정 수치 (기획서 4-1, 5 SwingConfig).
// 지금 코드가 쓰는 값만 둔다. 자동 조준 · 차지 스윙 · 환호 스윙 값은 그 기능을 만들 때 기획서 5절 값으로 추가한다.
[CreateAssetMenu(fileName = "SwingConfig", menuName = "Scriptable Objects/SwingConfig")]
public class SwingConfig : ScriptableObject
{
    [Header("판정")]
    public float hitRange = 2.2f;              // 부채꼴 사거리 (m)
    public float hitAngle = 90f;               // 부채꼴 각도

    [Header("스윙")]
    public float baseSwingDuration = 0.32f;    // 선딜 0.08 · 판정 0.06 · 후딜 0.18
    public float swingCooldown = 1f;           // 스윙 시작부터 다음 스윙까지 기다리는 시간
    public float inputBufferTime = 0.2f;       // 쿨다운이 끝나기 이 시간 전부터 누른 키만 기억했다가 씀
}
