using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 적 풀. 적을 미리 만들어 꺼 두고, 필요할 때 꺼내 쓰고(Get) 다 쓰면 돌려놓는다(Return).
// Instantiate · Destroy를 반복하지 않으므로 가비지(GC) 때문에 화면이 멈칫하지 않는다.
// 웨이브를 만들기 전까지는 테스트용 자동 스폰으로 웨이브 1처럼 묶음 단위로 꺼낸다.
public class EnemyPool : MonoBehaviour
{
    // 테스트용 자동 스폰 고정값 (기획서 웨이브 규칙)
    private const float TestSpawnStagger = 0.4f;       // 묶음 안에서 한 마리씩 나오는 간격 (초)
    private const float TestEmptyWait = 3f;            // 적을 다 잡았으면 묶음 간격 대신 이만큼만 기다림 (초)
    private const float TestSpawnRingRadius = 10f;     // 아레나 가운데(풀 위치)에서 이 거리 둘레에 꺼냄 (레일 안쪽 12m)
    private const float TestMinPlayerDistance = 4f;    // 플레이어와 이보다 가까우면 반대쪽에 꺼냄

    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform player;           // 적이 쫓아갈 대상. 꺼낼 때 넘겨준다
    [SerializeField] private int poolCount = 30;         // 미리 만들어 둘 수 = 동시에 나올 수 있는 최대 수

    [Header("테스트용 자동 스폰 (웨이브를 만들면 지움)")]
    [SerializeField] private bool useTestAutoSpawn = true;
    [SerializeField] private int testGroupSize = 5;              // 한 묶음 수
    [SerializeField] private float testGroupInterval = 16f;      // 묶음 간격 (초)
    [SerializeField] private int testNextGroupAliveAtMost = 3;   // 나와 있는 적이 이 수 이하일 때만 다음 묶음

    private List<Enemy> waitingEnemies = new List<Enemy>();    // 꺼져서 기다리는 적
    private List<Enemy> activeEnemies = new List<Enemy>();     // 지금 나와 있는 적

    private float groupElapsedTime;   // 마지막 묶음을 시작한 뒤 지난 시간
    private int pendingSpawnCount;    // 이번 묶음에서 아직 안 나온 수
    private float spawnElapsedTime;   // 마지막으로 한 마리 꺼낸 뒤 지난 시간

    private void Awake()
    {
        for (int i = 0; i < poolCount; i++)
            CreateEnemy();
    }

    // 적 하나를 만들어서 꺼 두고 대기 줄에 넣는다 (Awake에서 poolCount번만 부름)
    private void CreateEnemy()
    {
        GameObject enemyObject = Instantiate(enemyPrefab, transform);
        enemyObject.SetActive(false);

        Enemy enemy = enemyObject.GetComponent<Enemy>();
        waitingEnemies.Add(enemy);
    }

    // 적 하나를 position에 꺼낸다. 높이는 플레이어와 같게 맞춘다 (둘 다 중력 없음)
    // 남은 적이 없으면(poolCount마리가 다 나와 있으면) 꺼내지 않고 null을 돌려준다
    public Enemy Get(Vector3 position)
    {
        if (waitingEnemies.Count == 0)
            return null;

        // 맨 뒤의 적을 꺼낸다 (맨 뒤에서 빼면 나머지를 앞으로 당기지 않아서 빠르다)
        int lastIndex = waitingEnemies.Count - 1;
        Enemy enemy = waitingEnemies[lastIndex];
        waitingEnemies.RemoveAt(lastIndex);

        position.y = player.position.y;
        enemy.Spawn(position, player, this);   // 켜기 전에 위치 · 상태부터 정한다
        enemy.gameObject.SetActive(true);

        activeEnemies.Add(enemy);
        return enemy;
    }

    // 다 쓴 적(죽은 적)을 끄고 대기 줄로 돌려놓는다
    public void Return(Enemy enemy)
    {
        if (enemy.gameObject.activeSelf == false)
            return;   // 이미 돌려놓은 적

        enemy.gameObject.SetActive(false);
        activeEnemies.Remove(enemy);
        waitingEnemies.Add(enemy);
    }

    // 테스트 키 (웨이브를 만들면 지움)
    // O = 하나 꺼내기, P = 마지막 적 돌려놓기, F1 = 나와 있는 적 수, F2 = 기다리는 적 수
    private void Update()
    {
        if (useTestAutoSpawn)
            UpdateTestAutoSpawn();

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.oKey.wasPressedThisFrame)
            SpawnAtArenaEdge();

        if (Keyboard.current.pKey.wasPressedThisFrame && activeEnemies.Count > 0)
        {
            Enemy lastEnemy = activeEnemies[activeEnemies.Count - 1];
            Return(lastEnemy);
        }

        if (Keyboard.current.f1Key.wasPressedThisFrame)
            Debug.Log("나와 있는 적: " + activeEnemies.Count);

        if (Keyboard.current.f2Key.wasPressedThisFrame)
            Debug.Log("기다리는 적: " + waitingEnemies.Count);
    }

    // 테스트용 자동 스폰: 나와 있는 적이 적고 묶음 간격이 지나면, 한 묶음을 0.4초 간격으로 한 마리씩 꺼낸다
    private void UpdateTestAutoSpawn()
    {
        groupElapsedTime += Time.deltaTime;
        spawnElapsedTime += Time.deltaTime;

        // 1. 이번 묶음에서 아직 안 나온 적을 한 마리씩 꺼낸다
        if (pendingSpawnCount > 0)
        {
            if (spawnElapsedTime >= TestSpawnStagger)
            {
                SpawnAtArenaEdge();
                pendingSpawnCount--;
                spawnElapsedTime = 0f;
            }
            return;
        }

        // 2. 다음 묶음: 나와 있는 적이 적고 묶음 간격이 지났을 때. 적을 다 잡았으면 짧게만 기다린다
        float waitTime = testGroupInterval;
        if (activeEnemies.Count == 0)
            waitTime = Mathf.Min(testGroupInterval, TestEmptyWait);

        if (activeEnemies.Count <= testNextGroupAliveAtMost && groupElapsedTime >= waitTime)
        {
            pendingSpawnCount = testGroupSize;
            groupElapsedTime = 0f;
            spawnElapsedTime = TestSpawnStagger;   // 첫 마리는 바로 나오게
        }
    }

    // 아레나 가장자리 둘레(풀 위치가 가운데)의 무작위 자리에 하나 꺼낸다. 플레이어와 가까우면 반대쪽에 꺼낸다
    private void SpawnAtArenaEdge()
    {
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * TestSpawnRingRadius;

        // 플레이어와의 거리는 바닥 기준으로 잰다
        Vector3 position = transform.position + offset;
        Vector3 toPlayer = player.position - position;
        toPlayer.y = 0f;
        if (toPlayer.magnitude < TestMinPlayerDistance)
            position = transform.position - offset;

        Get(position);
    }
}
