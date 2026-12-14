using TMPro;
using UnityEngine;

// 웨이브 번호와 이번 웨이브에 남은 적 수 (왼쪽 위). 남은 적에는 아직 안 나온 적(예고 중 포함)도 들어간다.
public class UI_Wave : MonoBehaviour
{
    [SerializeField] private TextData textData;
    [SerializeField] private TMP_Text waveText;     // 예: 웨이브 2 / 6
    [SerializeField] private TMP_Text remainText;   // 예: 남은 적 14
    [SerializeField] private RunManager runManager;     // 웨이브 번호 · 전체 웨이브 수
    [SerializeField] private WaveManager waveManager;   // 남은 적 수

    // 지금 글자에 쓰여 있는 값. 바뀔 때만 다시 쓴다 (매 프레임 새 글자를 만들지 않게). 처음에는 나올 수 없는 값이라 첫 프레임에 쓴다 (남은 적은 -1도 나와서 -2)
    private int shownWaveNumber = -1;
    private int shownRemainCount = -2;

    private void Update()
    {
        ShowWave();
        ShowRemain();
    }

    private void ShowWave()
    {
        int waveNumber = runManager.WaveNumber;
        if (waveNumber == shownWaveNumber)
            return;

        shownWaveNumber = waveNumber;
        waveText.SetText(string.Format(textData.waveFormat, waveNumber, runManager.WaveCount));
    }

    // 첫 웨이브 전(조작 안내 중)이면 남은 적 대신 "조작 연습 중"
    private void ShowRemain()
    {
        int remainCount = waveManager.RemainingEnemyCount;
        if (remainCount == shownRemainCount)
            return;

        shownRemainCount = remainCount;
        if (remainCount < 0)
            remainText.SetText(textData.beforeFirstWave);
        else
            remainText.SetText(string.Format(textData.remainFormat, remainCount));
    }
}
