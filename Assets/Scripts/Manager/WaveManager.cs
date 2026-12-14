using System.Collections.Generic;
using UnityEngine;

// 웨이브 하나를 진행한다: 묶음 단위로 적을 꺼내고(바닥 예고 원 1초 → 등장), 다 잡으면 클리어.
// 어느 웨이브를 할지는 RunManager가 StartWave로 정한다. 이 오브젝트 위치 = 아레나 가운데.
public class WaveManager : MonoBehaviour
{
    // 묶음 진행 규칙 (웨이브마다 같음)
    private const int NextGroupAliveAtMost = 3;    // 남은 적(예고 중 포함)이 이 수 이하일 때만 다음 묶음
    private const float EmptyWait = 3f;            // 적이 하나도 없으면 묶음 간격 대신 이만큼만 기다림 (초). 웨이브 첫 묶음도 이만큼 뒤
    private const float SpawnStagger = 0.4f;       // 묶음 안에서 한 마리씩 예고하는 간격 (초)
    private const float SpawnTelegraphTime = 1f;   // 예고 원을 띄운 뒤 적이 나올 때까지 (초)

    // 스폰 자리: 아레나 가운데에서 SpawnRingRadius m 떨어진 8곳 (레일 변 가운데 쪽: 0° · 45° · 90° …)
    private const int SpawnPointCount = 8;
    private const float SpawnRingRadius = 8f;      // 레일 안쪽 12m보다 4m 안 (10m는 위 · 아래 예고 원이 화면 밖에 나올 때가 있었음)
    private const float SpawnSpread = 1.5f;        // 스폰 자리 둘레 이 반지름 안에 흩어서 꺼냄 (m). 예고 원이 겹치지 않게
    private const float MinPlayerDistance = 4f;    // 플레이어와 이보다 가까우면 반대쪽 스폰 자리에 꺼냄
    private const float SpawnClearDistance = 1.5f; // 적을 꺼내는 순간 플레이어와 이보다 가까우면 이 거리만큼 비켜서 꺼냄 (m). 몸이 겹쳐 끼이지 않게

    [SerializeField] private EnemyPool enemyPool;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject spawnMarkerPrefab;   // 예고 바닥 원 (Art/Prefab/SpawnMarker)

    // 예고 중인 적 하나 (바닥 원이 떠 있고 아직 안 나옴)
    private class PendingSpawn
    {
        public Vector3 position;
        public float remainTime;
        public GameObject marker;
    }

    private WaveData wave;              // 지금 웨이브. null이면 아무것도 안 함
    private int nextGroupIndex;         // 다음에 시작할 묶음 번호
    private int groupRemainCount;       // 지금 묶음에서 아직 예고 안 한 적 수
    private int groupSpawnPoint;        // 지금 묶음의 스폰 자리 번호 (0 ~ 7)
    private float groupElapsedTime;     // 마지막 묶음을 시작한 뒤 지난 시간
    private float staggerElapsedTime;   // 마지막으로 한 마리 예고한 뒤 지난 시간
    private int spawnedCount;           // 이번 웨이브에 예고가 끝나 나온 적 수

    private List<PendingSpawn> pendingSpawns = new List<PendingSpawn>();
    private List<GameObject> idleMarkers = new List<GameObject>();   // 꺼져서 기다리는 예고 원 (다시 씀)

    // 묶음을 다 시작했고, 예고 안 한 적 · 예고 중인 적 · 나와 있는 적이 없으면 클리어
    public bool IsWaveCleared => wave != null && nextGroupIndex >= wave.groupSizes.Length && groupRemainCount == 0 && pendingSpawns.Count == 0 && enemyPool.ActiveCount == 0;

    // 이번 웨이브에 남은 적 수 = 아직 안 나온 적(예고 중 포함) + 나와 있는 적. 첫 웨이브 전(조작 안내 중)이면 -1
    public int RemainingEnemyCount
    {
        get
        {
            if (wave == null)
                return -1;
            return wave.TotalEnemyCount - spawnedCount + enemyPool.ActiveCount;
        }
    }

    // 새 웨이브 시작. 아레나가 비어 있으므로 첫 묶음은 EmptyWait 뒤에 나온다
    public void StartWave(WaveData newWave)
    {
        wave = newWave;
        nextGroupIndex = 0;
        groupRemainCount = 0;
        groupElapsedTime = 0f;
        spawnedCount = 0;
    }

    private void Update()
    {
        if (wave == null)
            return;

        groupElapsedTime += Time.deltaTime;
        staggerElapsedTime += Time.deltaTime;

        // 1. 예고가 끝난 적을 꺼낸다 (지우면서 돌기 때문에 뒤에서부터 본다)
        for (int i = pendingSpawns.Count - 1; i >= 0; i--)
        {
            PendingSpawn pending = pendingSpawns[i];
            pending.remainTime -= Time.deltaTime;
            if (pending.remainTime > 0f)
                continue;

            // 풀(30마리)이 동시에 나올 수 있는 적(남은 3 + 한 묶음 최대 9)보다 넉넉해서 null이 나오지 않는다
            // 예고 원 위에 플레이어가 서 있으면 몸이 겹치지 않게 비킨 자리에 꺼낸다
            enemyPool.Get(GetClearSpawnPosition(pending.position));
            spawnedCount++;

            pending.marker.SetActive(false);
            idleMarkers.Add(pending.marker);
            pendingSpawns.RemoveAt(i);
        }

        // 2. 지금 묶음에서 아직 예고 안 한 적을 SpawnStagger 간격으로 한 마리씩 예고한다
        if (groupRemainCount > 0)
        {
            if (staggerElapsedTime >= SpawnStagger)
            {
                StartSpawnTelegraph();
                groupRemainCount--;
                staggerElapsedTime = 0f;
            }
            return;
        }

        // 3. 다음 묶음: 남은 적이 적고 묶음 간격이 지났을 때. 적이 하나도 없으면 짧게만 기다린다
        if (nextGroupIndex >= wave.groupSizes.Length)
            return;

        int aliveCount = enemyPool.ActiveCount + pendingSpawns.Count;
        float waitTime = wave.groupGap;
        if (aliveCount == 0)
            waitTime = Mathf.Min(wave.groupGap, EmptyWait);

        if (aliveCount <= NextGroupAliveAtMost && groupElapsedTime >= waitTime)
        {
            groupRemainCount = wave.groupSizes[nextGroupIndex];
            nextGroupIndex++;
            groupSpawnPoint = Random.Range(0, SpawnPointCount);   // 묶음마다 무작위 스폰 자리 하나
            groupElapsedTime = 0f;
            staggerElapsedTime = SpawnStagger;   // 첫 마리는 바로 예고
        }
    }

    // 지금 묶음의 스폰 자리 둘레에 예고 원을 띄우고, SpawnTelegraphTime 뒤에 적을 꺼내도록 기억해 둔다
    private void StartSpawnTelegraph()
    {
        // 1. 스폰 자리 둘레에 흩은 자리. 플레이어와 가까우면 반대쪽 스폰 자리로 바꾼다 (이 묶음의 남은 적도 그쪽에서 나옴)
        Vector3 position = GetSpawnPosition(groupSpawnPoint);
        Vector3 toPlayer = player.position - position;
        toPlayer.y = 0f;
        if (toPlayer.magnitude < MinPlayerDistance)
        {
            groupSpawnPoint = (groupSpawnPoint + SpawnPointCount / 2) % SpawnPointCount;
            position = GetSpawnPosition(groupSpawnPoint);
        }

        // 2. 예고 원을 바닥에 띄운다 (꺼진 원이 있으면 다시 쓰고, 없으면 새로 만든다). 높이는 바닥 + 0.05m (적 공격 예고와 같음)
        GameObject marker;
        if (idleMarkers.Count > 0)
        {
            int lastIndex = idleMarkers.Count - 1;
            marker = idleMarkers[lastIndex];
            idleMarkers.RemoveAt(lastIndex);
        }
        else
        {
            marker = Instantiate(spawnMarkerPrefab, transform);
        }
        marker.transform.position = new Vector3(position.x, transform.position.y + 0.05f, position.z);
        marker.SetActive(true);

        // 3. 예고가 끝나면 Update가 꺼낸다
        PendingSpawn pending = new PendingSpawn();
        pending.position = position;
        pending.remainTime = SpawnTelegraphTime;
        pending.marker = marker;
        pendingSpawns.Add(pending);
    }

    // index번 스폰 자리(아레나 가운데에서 SpawnRingRadius m, index × 45° 방향) 둘레 SpawnSpread m 안의 무작위 자리
    private Vector3 GetSpawnPosition(int index)
    {
        float angle = index * (360f / SpawnPointCount) * Mathf.Deg2Rad;
        Vector3 spawnPoint = transform.position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * SpawnRingRadius;

        Vector2 spread = Random.insideUnitCircle * SpawnSpread;
        return spawnPoint + new Vector3(spread.x, 0f, spread.y);
    }

    // 적을 꺼낼 자리. 플레이어와 SpawnClearDistance m보다 가까우면 플레이어 반대쪽으로 그만큼 떨어진 자리로 옮긴다
    // (캐릭터 컨트롤러끼리는 겹친 채로 서로 밀어내지 않아서, 겹쳐 나오면 끼인다)
    private Vector3 GetClearSpawnPosition(Vector3 position)
    {
        Vector3 fromPlayer = position - player.position;
        fromPlayer.y = 0f;
        if (fromPlayer.magnitude >= SpawnClearDistance)
            return position;

        // 플레이어와 같은 자리면 아레나 가운데 쪽으로 (레일 밖으로 나가지 않게)
        if (fromPlayer.magnitude < 0.01f)
        {
            fromPlayer = transform.position - player.position;
            fromPlayer.y = 0f;
        }

        Vector3 clearPosition = player.position + fromPlayer.normalized * SpawnClearDistance;
        clearPosition.y = position.y;
        return clearPosition;
    }
}
