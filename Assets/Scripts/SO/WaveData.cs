using UnityEngine;

// 웨이브 하나의 구성. 웨이브마다 에셋 1개 (WaveData_1 ~ WaveData_6).
// 적 종류가 칩 경비원 하나뿐이라 묶음마다 적 수만 둔다. 지금 코드가 쓰는 값만 둔다.
// 묶음 진행 규칙(남은 적 3 이하 · 다 잡으면 3초 · 0.4초 간격 · 예고 1초)은 웨이브마다 같아서 WaveManager의 상수.
[CreateAssetMenu(fileName = "WaveData", menuName = "Scriptable Objects/WaveData")]
public class WaveData : ScriptableObject
{
    public int[] groupSizes;   // 묶음마다 적 수 (순서 = 나오는 순서)
    public float groupGap;     // 묶음 간격 (초). 직전 묶음이 나온 뒤 이 시간이 지나야 다음 묶음

    // 이 웨이브의 적 전체 수 (묶음 수의 합)
    public int TotalEnemyCount
    {
        get
        {
            int total = 0;
            foreach (int size in groupSizes)
                total += size;
            return total;
        }
    }
}
