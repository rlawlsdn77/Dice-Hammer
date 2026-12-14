using UnityEngine;

// 면 종류. 값 = 면 숫자(pip)
public enum FaceType { Mark = 1, Combo = 2, Lightning = 3, Shield = 4, Smash = 5, Blast = 6 }

// 주사위 면 하나의 수치. 면마다 에셋 1개 (FaceData_1_Mark 등 6개).
// 효과 수치는 면 6개가 같은 칸을 갖고, 자기 면 효과에 쓰는 칸만 채운다 (나머지는 0).
[CreateAssetMenu(fileName = "FaceData", menuName = "Scriptable Objects/FaceData")]
public class FaceData : ScriptableObject
{
    public int pip;            // 면 숫자 (1~6)
    public FaceType faceType;  // 어떤 면 효과를 낼지
    public float damage;       // 해머로 친 적에게 주는 피해

    [Header("표시 (발밑 십자 칸 · 면 효과 표)")]
    public string displayName;              // 면 효과 이름 (면 효과 표 · 조작 안내와 같은 이름)
    [Tooltip("면 효과 표의 짧은 설명. {0} · {1}에 효과 수치가 들어간다 — 1 표식: {0} 피해 증가 %, {1} 시간 / 2 연타: {0} 타격 수 / 3 번개: {0} 옮겨 가는 수 / 4 방패: {0} 시간 / 5 강타: {0} 거리 / 6 폭발: {0} 반지름")]
    public string description;
    public Color faceColor = Color.white;   // 칸 색. 바닥 초록 · 금색 칸과 헷갈리지 않게 초록 · 노랑은 안 쓴다
    public Sprite faceIcon;                 // 숫자 아래 작은 흰 아이콘 (Art/Icon)

    [Header("1 표식")]
    public float markDuration;      // 표식 지속 시간 (초)
    public float markDamageBonus;   // 표식이 붙은 적이 받는 피해 증가 (0.2 = +20%)

    [Header("2 연타")]
    public int comboHitCount = 2;   // 타격 수 (첫 타격 포함). 첫 타격 뒤 comboInterval초마다 한 번씩 더
    public float comboInterval;     // 다음 타격까지 (초). 매번 damage만큼

    [Header("3 번개")]
    public int chainCount;          // 옮겨 가는 적 수
    public float chainRange;        // 맞은 적에서 이 거리(m) 안의 적에게 옮겨 감
    public float chainDamage;       // 옮겨 간 적에게 주는 피해

    [Header("4 방패")]
    public float barrierDuration;   // 보호막(1겹) 지속 시간 (초)

    [Header("5 강타")]
    public float knockbackDistance; // 넉백 거리 (m)

    [Header("6 폭발")]
    public float blastOffset;       // 원 가운데까지 거리 (정면, m)
    public float blastRadius;       // 원 반지름 (m). 부채꼴 대신 이 원으로 판정
}
