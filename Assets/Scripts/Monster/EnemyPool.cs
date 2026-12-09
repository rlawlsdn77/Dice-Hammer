using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 적 풀. 적을 미리 만들어 꺼 두고, 필요할 때 꺼내 쓰고(Get) 다 쓰면 돌려놓는다(Return).
// Instantiate · Destroy를 반복하지 않으므로 가비지(GC) 때문에 화면이 멈칫하지 않는다.
public class EnemyPool : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int poolCount = 30;         // 미리 만들어 둘 수 = 동시에 나올 수 있는 최대 수
    [SerializeField] private float testSpawnRadius = 8f; // 테스트 키 O: 풀 위치에서 이 반지름 안에 꺼냄

    private Queue<Enemy> waitingEnemies = new Queue<Enemy>();  // 꺼져서 기다리는 적
    private List<Enemy> activeEnemies = new List<Enemy>();     // 지금 나와 있는 적
    private Transform player;

    private void Awake()
    {
        // 플레이어는 여기서 한 번만 찾고, 적을 꺼낼 때 넘겨준다
        player = GameObject.FindGameObjectWithTag("Player").transform;

        for (int i = 0; i < poolCount; i++)
            CreateEnemy();
    }

    // 적 하나를 만들어서 꺼 두고 대기 줄에 넣는다 (Awake에서 poolCount번만 부름)
    private void CreateEnemy()
    {
        GameObject enemyObject = Instantiate(enemyPrefab, transform);
        enemyObject.SetActive(false);

        Enemy enemy = enemyObject.GetComponent<Enemy>();
        waitingEnemies.Enqueue(enemy);
    }

    // 적 하나를 position에 꺼낸다. 높이는 플레이어와 같게 맞춘다 (둘 다 중력 없음)
    // 남은 적이 없으면(poolCount마리가 다 나와 있으면) 꺼내지 않고 null을 돌려준다
    public Enemy Get(Vector3 position)
    {
        if (waitingEnemies.Count == 0)
            return null;

        Enemy enemy = waitingEnemies.Dequeue();
        position.y = player.position.y;
        enemy.Spawn(position, player);   // 켜기 전에 위치 · 상태부터 정한다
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
        waitingEnemies.Enqueue(enemy);
    }

    // 테스트 키 (웨이브 작업 때 지움): O = 아무 위치에 하나 꺼내기, P = 마지막에 꺼낸 적 돌려놓기
    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.oKey.wasPressedThisFrame)
        {
            // 반지름이 testSpawnRadius 만큼의 원 내에 무작위 Vector2 값을 반환하여 해당 위치에 Get을 진행한다.
            Vector2 offset = Random.insideUnitCircle * testSpawnRadius;
            Get(transform.position + new Vector3(offset.x, 0f, offset.y));
        }

        if (Keyboard.current.pKey.wasPressedThisFrame && activeEnemies.Count > 0)
        {
            // activeEnemies에서 마지막으로 스폰된 Enemy를 Return한다.
            Enemy lastEnemy = activeEnemies[activeEnemies.Count - 1];
            Return(lastEnemy);
        }
    }
}
