using System;
using UnityEngine;

// 웨이브 하나의 구성과 묶음 진행 규칙. 웨이브마다 에셋 1개 (WaveData_1 ~).
// 묶음마다 종류별 적 수를 두고, 묶음 안에서는 섞어서 한 마리씩 나온다. 스폰 자리 · 예고 시간은 ArenaData.
[CreateAssetMenu(fileName = "WaveData", menuName = "Scriptable Objects/WaveData")]
public class WaveData : ScriptableObject
{
    // 한 종류의 적 수
    [Serializable]
    public class EnemyCount
    {
        public EnemyType type;
        public int count;
    }

    // 묶음 하나 = 종류별 적 수
    [Serializable]
    public class WaveGroup
    {
        public EnemyCount[] enemies;

        public int TotalCount
        {
            get
            {
                int total = 0;
                foreach (EnemyCount enemy in enemies)
                    total += enemy.count;
                return total;
            }
        }
    }

    public WaveGroup[] groups;   // 묶음 (순서 = 나오는 순서)
    public float groupGap;       // 묶음 간격 (초). 직전 묶음이 나온 뒤 이 시간이 지나야 다음 묶음
    public int clearChips;       // 클리어하면 들어오는 칩 (기획서 4-4)

    [Header("묶음 진행 규칙")]
    public int startWhenAliveAtMost = 3;   // 남은 적(예고 중 포함)이 이 수 이하일 때만 다음 묶음
    public float emptyWait = 3f;           // 적이 하나도 없으면 묶음 간격 대신 이만큼만 기다림 (초). 웨이브 첫 묶음도 이만큼 뒤
    public float spawnStagger = 0.4f;      // 묶음 안에서 한 마리씩 예고하는 간격 (초)

    // 이 웨이브의 적 전체 수 (묶음 수의 합)
    public int TotalEnemyCount
    {
        get
        {
            int total = 0;
            foreach (WaveGroup group in groups)
                total += group.TotalCount;
            return total;
        }
    }
}
