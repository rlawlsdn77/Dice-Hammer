using UnityEngine;

// 한 판의 웨이브 구성. 씬의 RunManager에 어느 에셋을 넣느냐로 판 길이를 고른다
// (RunData_Normal = 웨이브 6개, RunData_Short = 테스트용 짧은 판).
[CreateAssetMenu(fileName = "RunData", menuName = "Scriptable Objects/RunData")]
public class RunData : ScriptableObject
{
    public string displayName;   // 플레이 기록(playlog.csv)에 남는 이름
    public WaveData[] waves;     // 순서대로 진행, 마지막을 클리어하면 판 클리어
}
