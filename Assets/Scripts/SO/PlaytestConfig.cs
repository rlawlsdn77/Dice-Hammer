using UnityEngine;

// 플레이테스트 도구 수치: 일시정지 화면 테스트 설정의 바꿀 값, 플레이 기록 파일.
// 기본값(화면 세로 · 스윙 쿨다운)은 PlayerConfig · SwingConfig에 있고, 여기에는 1 · 2 키로 바꿀 값만 둔다.
[CreateAssetMenu(fileName = "PlaytestConfig", menuName = "Scriptable Objects/PlaytestConfig")]
public class PlaytestConfig : ScriptableObject
{
    [Header("일시정지 중 1 · 2 키 (기본값 ↔ 이 값)")]
    public float altViewHeight = 12f;       // 1: 화면 세로 (m). 기본은 PlayerConfig.viewHeight 15
    public float altSwingCooldown = 0.7f;   // 2: 스윙 쿨다운 (초). 기본은 SwingConfig.swingCooldown 1

    [Header("개발 키")]
    public int devChips = 100;              // F5: 칩을 이만큼 더함

    [Header("플레이 기록 (Application.persistentDataPath 아래)")]
    public string logFileName = "playlog.csv";
    public int logWaveColumns = 6;          // 웨이브별 걸린 시간 칸 수 (짧은 판 · 쓰러진 판은 앞 칸만 채움)
}
