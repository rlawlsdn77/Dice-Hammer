using System;
using UnityEngine;

// 이번 판의 칩 (판이 끝나면 사라짐). 적을 처치하면 그 적의 chipReward만큼 들어오고(EnemyConfig),
// 웨이브를 클리어하면 RunManager가 클리어 칩을 넣는다(WaveData). 각인소(UI_EngraveShop)에서 쓴다.
public class ChipWallet : MonoBehaviour
{
    [SerializeField] private EnemyPool enemyPool;
    [SerializeField] private UI_DamageNumbers damageNumbers;   // 처치한 적 머리 위 "+칩"

    public int Chips { get; private set; }

    // 판 동안 번 칩 · 쓴 칩 (플레이 기록)
    public int EarnedTotal { get; private set; }
    public int SpentTotal { get; private set; }

    public event Action OnChanged;

    private void OnEnable()
    {
        enemyPool.OnEnemyKilled += HandleEnemyKilled;
    }

    private void OnDisable()
    {
        enemyPool.OnEnemyKilled -= HandleEnemyKilled;
    }

    private void HandleEnemyKilled(Enemy enemy)
    {
        int reward = enemy.Config.chipReward;
        if (reward <= 0)
            return;

        Add(reward);
        damageNumbers.ShowChips(enemy.transform.position, reward);
    }

    public void Add(int amount)
    {
        Chips += amount;
        EarnedTotal += amount;
        OnChanged?.Invoke();
    }

    // 칩이 충분하면 쓰고 true
    public bool TrySpend(int amount)
    {
        if (Chips < amount)
            return false;

        Chips -= amount;
        SpentTotal += amount;
        OnChanged?.Invoke();
        return true;
    }
}
