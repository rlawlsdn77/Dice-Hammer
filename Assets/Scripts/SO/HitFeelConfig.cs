using UnityEngine;

// 타격감 수치 (히트스톱). 화면 흔들림 · 소리는 그 기능을 만들 때 추가한다.
// 지금 코드가 쓰는 값만 둔다.
[CreateAssetMenu(fileName = "HitFeelConfig", menuName = "Scriptable Objects/HitFeelConfig")]
public class HitFeelConfig : ScriptableObject
{
    [Header("히트스톱 (초). 한 번에 여러 개가 겹치면 가장 긴 것 하나만")]
    public float normalHitStop = 0.05f;    // 해머로 적을 맞힘
    public float pairHitStop = 0.1f;       // 조합이 터짐
    public float jackpotHitStop = 0.2f;    // 잭팟
    public float hurtHitStop = 0.05f;      // 플레이어가 맞음
}
