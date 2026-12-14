using System.Collections.Generic;
using UnityEngine;

// 웨이브 하나를 진행한다: 묶음 단위로 적을 꺼내고(바닥 예고 원 → 등장), 다 잡으면 클리어.
// 어느 웨이브를 할지는 RunManager가 StartWave로 정한다. 이 오브젝트 위치 = 아레나 가운데.
// 묶음 규칙은 WaveData, 스폰 자리 · 예고 시간은 ArenaData. 스폰 자리 · 예고 원은 편집 중에 미리 만들어 둔다 (Bake).
public class WaveManager : MonoBehaviour, IBakeable
{
    [SerializeField] private ArenaData arenaData;
    [SerializeField] private FeedbackConfig feedbackConfig;   // 예고 원 높이
    [SerializeField] private EnemyPool enemyPool;
    [SerializeField] private Transform player;
    [SerializeField] private PrebakedPool spawnMarkers;       // 미리 만든 예고 바닥 원 (자식 SpawnMarkers)

    [Header("편집 중에 채움 (Bake)")]
    [SerializeField] private Vector3[] spawnPoints;           // 스폰 자리 (아레나 가운데 기준, ArenaData 개수 · 반지름으로 계산)

    // 예고 중인 적 하나 (바닥 원이 떠 있고 아직 안 나옴)
    private class PendingSpawn
    {
        public EnemyType type;
        public Vector3 position;
        public float remainTime;
        public GameObject marker;   // 예고 원이 모자라 못 띄웠으면 null
    }

    private WaveData wave;              // 지금 웨이브. null이면 아무것도 안 함
    private int nextGroupIndex;         // 다음에 시작할 묶음 번호
    private List<EnemyType> groupQueue = new List<EnemyType>();   // 지금 묶음에서 아직 예고 안 한 적 (섞어 둔 순서, 뒤에서부터 꺼냄)
    private int groupSpawnPoint;        // 지금 묶음의 스폰 자리 번호
    private float groupElapsedTime;     // 마지막 묶음을 시작한 뒤 지난 시간
    private float staggerElapsedTime;   // 마지막으로 한 마리 예고한 뒤 지난 시간
    private int spawnedCount;           // 이번 웨이브에 예고가 끝나 나온 적 수
    private bool hasWarnedPoolEmpty;    // 풀이 비었다는 경고를 이미 띄웠는지 (한 번만)

    private List<PendingSpawn> pendingSpawns = new List<PendingSpawn>();

    // 묶음을 다 시작했고, 예고 안 한 적 · 예고 중인 적 · 나와 있는 적이 없으면 클리어
    public bool IsWaveCleared => wave != null && nextGroupIndex >= wave.groups.Length && groupQueue.Count == 0 && pendingSpawns.Count == 0 && enemyPool.ActiveCount == 0;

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

    // 편집 중: 스폰 자리를 계산해 두고 예고 원을 spawnMarkerCount개로 맞춘다
    public void Bake()
    {
#if UNITY_EDITOR
        Vector3[] points = new Vector3[arenaData.spawnPointCount];
        for (int i = 0; i < points.Length; i++)
        {
            float angle = i * (360f / points.Length) * Mathf.Deg2Rad;
            points[i] = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * arenaData.spawnRingRadius;
        }
        if (spawnPoints == null || System.Linq.Enumerable.SequenceEqual(spawnPoints, points) == false)
        {
            BakeUtility.Record(this);
            spawnPoints = points;
            BakeUtility.Done(this);
        }

        spawnMarkers.Bake(arenaData.spawnMarkerCount);
#endif
    }

    // 새 웨이브 시작. 아레나가 비어 있으므로 첫 묶음은 emptyWait 뒤에 나온다
    public void StartWave(WaveData newWave)
    {
        wave = newWave;
        nextGroupIndex = 0;
        groupQueue.Clear();
        groupElapsedTime = 0f;
        spawnedCount = 0;
    }

    private void Update()
    {
        if (wave == null)
            return;

        groupElapsedTime += Time.deltaTime;
        staggerElapsedTime += Time.deltaTime;

        SpawnReadyEnemies();
        UpdateGroup();
    }

    // 예고가 끝난 적을 꺼낸다 (지우면서 돌기 때문에 뒤에서부터 본다).
    // 풀이 비어 있으면 예고 원을 그대로 두고 다음 프레임에 다시 꺼내 본다 (남은 적 수는 그대로)
    private void SpawnReadyEnemies()
    {
        for (int i = pendingSpawns.Count - 1; i >= 0; i--)
        {
            PendingSpawn pending = pendingSpawns[i];
            pending.remainTime -= Time.deltaTime;
            if (pending.remainTime > 0f)
                continue;

            // 예고 원 위에 플레이어가 서 있으면 몸이 겹치지 않게 비킨 자리에 꺼낸다
            Enemy enemy = enemyPool.Get(pending.type, GetClearSpawnPosition(pending.position));
            if (enemy == null)
            {
                WarnPoolEmpty();
                continue;
            }
            spawnedCount++;

            if (pending.marker != null)
                pending.marker.SetActive(false);
            pendingSpawns.RemoveAt(i);
        }
    }

    // 테스트용 (개발 키 F1): 이번 웨이브를 바로 끝낸다. 나와 있는 적 · 예고 중인 적 · 남은 묶음을 모두 없앤다 (다음 프레임에 클리어)
    public void SkipWaveForTest()
    {
        if (wave == null)
            return;

        enemyPool.ReturnAll();
        foreach (PendingSpawn pending in pendingSpawns)
        {
            if (pending.marker != null)
                pending.marker.SetActive(false);
        }
        pendingSpawns.Clear();
        groupQueue.Clear();
        nextGroupIndex = wave.groups.Length;
        spawnedCount = wave.TotalEnemyCount;
    }

    // 지금 묶음의 남은 적을 spawnStagger 간격으로 한 마리씩 예고하고, 다 했으면 다음 묶음을 시작할지 본다
    private void UpdateGroup()
    {
        // 1. 지금 묶음에서 아직 예고 안 한 적
        if (groupQueue.Count > 0)
        {
            if (staggerElapsedTime >= wave.spawnStagger)
            {
                int last = groupQueue.Count - 1;
                StartSpawnTelegraph(groupQueue[last]);
                groupQueue.RemoveAt(last);
                staggerElapsedTime = 0f;
            }
            return;
        }

        // 2. 다음 묶음: 남은 적이 적고 묶음 간격이 지났을 때. 적이 하나도 없으면 짧게만 기다린다
        if (nextGroupIndex >= wave.groups.Length)
            return;

        int aliveCount = enemyPool.ActiveCount + pendingSpawns.Count;
        float waitTime = wave.groupGap;
        if (aliveCount == 0)
            waitTime = Mathf.Min(wave.groupGap, wave.emptyWait);

        if (aliveCount <= wave.startWhenAliveAtMost && groupElapsedTime >= waitTime)
        {
            FillGroupQueue(wave.groups[nextGroupIndex]);
            nextGroupIndex++;
            groupSpawnPoint = Random.Range(0, spawnPoints.Length);   // 묶음마다 무작위 스폰 자리 하나
            groupElapsedTime = 0f;
            staggerElapsedTime = wave.spawnStagger;   // 첫 마리는 바로 예고
        }
    }

    // 지금 묶음의 스폰 자리 둘레에 예고 원을 띄우고, spawnTelegraphTime 뒤에 적을 꺼내도록 기억해 둔다
    private void StartSpawnTelegraph(EnemyType type)
    {
        // 1. 스폰 자리 둘레에 흩은 자리. 플레이어와 가까우면 반대쪽 스폰 자리로 바꾼다 (이 묶음의 남은 적도 그쪽에서 나옴)
        Vector3 position = GetSpawnPosition(groupSpawnPoint);
        Vector3 toPlayer = player.position - position;
        toPlayer.y = 0f;
        if (toPlayer.magnitude < arenaData.minPlayerDistance)
        {
            groupSpawnPoint = (groupSpawnPoint + spawnPoints.Length / 2) % spawnPoints.Length;
            position = GetSpawnPosition(groupSpawnPoint);
        }

        // 2. 미리 만든 예고 원을 바닥에 띄운다 (모자라면 원 없이 예고만)
        GameObject marker = spawnMarkers.Get();
        if (marker != null)
        {
            marker.transform.position = new Vector3(position.x, transform.position.y + feedbackConfig.telegraphHeight, position.z);
            marker.SetActive(true);
        }

        // 3. 예고가 끝나면 Update가 꺼낸다
        PendingSpawn pending = new PendingSpawn();
        pending.type = type;
        pending.position = position;
        pending.remainTime = arenaData.spawnTelegraphTime;
        pending.marker = marker;
        pendingSpawns.Add(pending);
    }

    // 묶음의 적을 종류별 수만큼 줄에 넣고 섞는다 (한 종류가 몰려 나오지 않게)
    private void FillGroupQueue(WaveData.WaveGroup group)
    {
        groupQueue.Clear();
        foreach (WaveData.EnemyCount enemy in group.enemies)
        {
            for (int i = 0; i < enemy.count; i++)
                groupQueue.Add(enemy.type);
        }

        for (int i = groupQueue.Count - 1; i > 0; i--)
        {
            int swapIndex = Random.Range(0, i + 1);
            EnemyType swap = groupQueue[i];
            groupQueue[i] = groupQueue[swapIndex];
            groupQueue[swapIndex] = swap;
        }
    }

    // index번 스폰 자리 둘레 spawnSpread m 안의 무작위 자리
    private Vector3 GetSpawnPosition(int index)
    {
        Vector2 spread = Random.insideUnitCircle * arenaData.spawnSpread;
        return transform.position + spawnPoints[index] + new Vector3(spread.x, 0f, spread.y);
    }

    // 적을 꺼낼 자리. 플레이어와 spawnClearDistance m보다 가까우면 플레이어 반대쪽으로 그만큼 떨어진 자리로 옮긴다
    // (캐릭터 컨트롤러끼리는 겹친 채로 서로 밀어내지 않아서, 겹쳐 나오면 끼인다)
    private Vector3 GetClearSpawnPosition(Vector3 position)
    {
        Vector3 fromPlayer = position - player.position;
        fromPlayer.y = 0f;
        if (fromPlayer.magnitude >= arenaData.spawnClearDistance)
            return position;

        // 플레이어와 같은 자리면 아레나 가운데 쪽으로 (레일 밖으로 나가지 않게)
        if (fromPlayer.magnitude < 0.01f)
        {
            fromPlayer = transform.position - player.position;
            fromPlayer.y = 0f;
        }

        Vector3 clearPosition = player.position + fromPlayer.normalized * arenaData.spawnClearDistance;
        clearPosition.y = position.y;
        return clearPosition;
    }

    // 풀이 비어 적을 못 꺼냈을 때 한 번만 알린다 (예고 원은 남겨 두고 다음 프레임에 다시 시도)
    private void WarnPoolEmpty()
    {
        if (hasWarnedPoolEmpty)
            return;

        hasWarnedPoolEmpty = true;
        Debug.LogWarning("[WaveManager] 적 풀이 비어 예고가 끝난 적을 못 꺼냈습니다. 자리가 나면 꺼냅니다. ArenaData의 적 풀 수를 늘리세요.");
    }
}
