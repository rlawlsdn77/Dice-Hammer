using UnityEngine;

// 아레나 '세븐스 핏'의 스폰 자리 · 스폰 규칙 · 적 풀 크기.
// 스폰 자리 · 예고 원 · 적 풀은 편집 중에 씬에 미리 만들어 둔다 (Tools → Dice Hammer → Bake, 플레이 · 빌드 직전에도 저절로).
[CreateAssetMenu(fileName = "ArenaData", menuName = "Scriptable Objects/ArenaData")]
public class ArenaData : ScriptableObject
{
    [Header("스폰 자리 (아레나 가운데 = WaveManager 위치 둘레, 편집 중에 계산해 둠)")]
    public int spawnPointCount = 8;          // 아레나 가운데 둘레에 같은 간격 (0° · 45° …)
    public float spawnRingRadius = 8f;       // 아레나 가운데에서 (m). 레일 안쪽 12m보다 4m 안 (10m는 위 · 아래 예고 원이 화면 밖에 나올 때가 있었음)

    [Header("스폰 규칙")]
    public float spawnSpread = 1.5f;         // 스폰 자리 둘레 이 반지름 안에 흩어서 꺼냄 (m). 예고 원이 겹치지 않게
    public float spawnTelegraphTime = 1f;    // 예고 원을 띄운 뒤 적이 나올 때까지 (초)
    public float minPlayerDistance = 4f;     // 예고할 자리가 플레이어와 이보다 가까우면 반대쪽 스폰 자리로 (m)
    public float spawnClearDistance = 1.5f;  // 적을 꺼내는 순간 플레이어와 이보다 가까우면 이만큼 비켜서 꺼냄 (m)

    [Header("미리 만들어 둘 개수")]
    public int spawnMarkerCount = 12;        // 스폰 예고 원. 동시에 예고 중인 적 최대 수 (남은 적 3 + 한 묶음 최대 9)
    public int enemyPoolCount = 30;          // 적 풀 = 동시에 나올 수 있는 최대 적 수
}
