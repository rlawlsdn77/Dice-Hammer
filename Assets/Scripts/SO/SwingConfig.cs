using UnityEngine;

// 스윙 · 판정 수치.
// 지금 코드가 쓰는 값만 둔다.
[CreateAssetMenu(fileName = "SwingConfig", menuName = "Scriptable Objects/SwingConfig")]
public class SwingConfig : ScriptableObject
{
    [Header("판정")]
    public float hitRange = 2.2f;              // 부채꼴 사거리 (m)
    public float hitAngle = 90f;               // 부채꼴 각도

    [Header("스윙 (선딜 → 판정 → 후딜)")]
    public float windupTime = 0.1f;            // 선딜: 휘두르기 전
    public float activeTime = 0.05f;           // 판정: 적을 맞히는 시간
    public float recoveryTime = 0.15f;         // 후딜: 휘두른 뒤
    public float swingCooldown = 1f;           // 스윙 시작부터 다음 스윙까지. 스윙 전체 시간보다 길어야 조합 기록이 안 빠짐
    public float inputBufferTime = 0.2f;       // 쿨다운이 끝나기 이 시간 전부터 누른 키만 기억했다가 씀

    // 스윙 전체 시간 (선딜 + 판정 + 후딜)
    public float SwingDuration => windupTime + activeTime + recoveryTime;
}
