using System;
using System.Collections.Generic;
using UnityEngine;

// 적 풀. 적은 종류마다 편집 중에 꺼진 자식으로 미리 만들어 두고(Bake), 필요할 때 꺼내 쓰고(Get) 다 쓰면 돌려놓는다(Return).
// 플레이 중에는 Instantiate · Destroy를 하지 않으므로 가비지(GC) 때문에 화면이 멈칫하지 않는다.
// 종류마다 자식 하나(ChipGuards 등)에 PrebakedPool이 있고, 몇 마리를 만들지는 그 프리팹의 EnemyConfig.poolCount.
// 언제 어디에 꺼낼지는 WaveManager가 정한다.
public class EnemyPool : MonoBehaviour, IBakeable
{
    [SerializeField] private PrebakedPool[] prebakedPools;   // 종류마다 미리 만든 적 (자식 ChipGuards · CardShielders …)
    [SerializeField] private Transform player;               // 적이 쫓아갈 대상
    [SerializeField] private UI_DamageNumbers damageNumbers; // 적 머리 위 피해 숫자

    private Dictionary<EnemyType, List<Enemy>> waitingEnemies = new Dictionary<EnemyType, List<Enemy>>();   // 종류별 꺼져서 기다리는 적
    private List<Enemy> activeEnemies = new List<Enemy>();   // 지금 나와 있는 적 (종류 상관없이)

    // 지금 나와 있는 적 수 (WaveManager가 남은 적 · 클리어를 셀 때 본다)
    public int ActiveCount => activeEnemies.Count;

    // 지금 나와 있는 적 (보스 소환 수 세기 등)
    public IReadOnlyList<Enemy> ActiveEnemies => activeEnemies;

    // 적이 쓰러지기 시작할 때마다 알림 (칩 · 기록이 받는다)
    public event Action<Enemy> OnEnemyKilled;

    // 편집 중: 종류마다 poolCount마리로 맞춰 둔다
    public void Bake()
    {
#if UNITY_EDITOR
        foreach (PrebakedPool prebakedPool in prebakedPools)
        {
            int count = prebakedPool.Prefab.GetComponent<Enemy>().Config.poolCount;
            prebakedPool.Bake(count);
        }
#endif
    }

    // 미리 만든 적을 종류별 대기 줄에 넣고 대상 · 풀 · 피해 숫자를 알려 준다
    private void Awake()
    {
        foreach (PrebakedPool prebakedPool in prebakedPools)
        {
            foreach (GameObject item in prebakedPool.Items)
            {
                Enemy enemy = item.GetComponent<Enemy>();
                enemy.Bind(this, player, damageNumbers);
                GetWaitingList(enemy.Type).Add(enemy);
            }
        }
    }

    private List<Enemy> GetWaitingList(EnemyType type)
    {
        if (waitingEnemies.TryGetValue(type, out List<Enemy> list) == false)
        {
            list = new List<Enemy>();
            waitingEnemies.Add(type, list);
        }
        return list;
    }

    // type 적 하나를 position에 꺼낸다. 높이는 플레이어와 같게 맞춘다 (둘 다 중력 없음)
    // 그 종류가 다 나와 있으면 꺼내지 않고 null을 돌려준다
    public Enemy Get(EnemyType type, Vector3 position)
    {
        List<Enemy> waiting = GetWaitingList(type);
        if (waiting.Count == 0)
            return null;

        // 맨 뒤의 적을 꺼낸다 (맨 뒤에서 빼면 나머지를 앞으로 당기지 않아서 빠르다)
        int lastIndex = waiting.Count - 1;
        Enemy enemy = waiting[lastIndex];
        waiting.RemoveAt(lastIndex);

        position.y = player.position.y;
        enemy.Spawn(position);   // 켜기 전에 위치 · 상태부터 정한다
        enemy.gameObject.SetActive(true);

        activeEnemies.Add(enemy);
        return enemy;
    }

    // 적이 쓰러지기 시작할 때 Enemy가 부른다
    public void NotifyKilled(Enemy enemy)
    {
        OnEnemyKilled?.Invoke(enemy);
    }

    // 나와 있는 적을 전부 조용히 돌려놓는다 (처치 · 환호 · 피해 숫자 없음). 개발 키 F1 · 보스가 쓰러질 때
    public void ReturnAll()
    {
        for (int i = activeEnemies.Count - 1; i >= 0; i--)
            Return(activeEnemies[i]);
    }

    // 다 쓴 적(죽은 적)을 끄고 대기 줄로 돌려놓는다
    public void Return(Enemy enemy)
    {
        if (enemy.gameObject.activeSelf == false)
            return;   // 이미 돌려놓은 적

        enemy.gameObject.SetActive(false);
        activeEnemies.Remove(enemy);
        GetWaitingList(enemy.Type).Add(enemy);
    }
}
