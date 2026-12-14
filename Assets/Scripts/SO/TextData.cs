using UnityEngine;

// 화면에 보이는 글자 (HUD · 판 결과 · 배너 · 일시정지). {0} · {1} 자리에 코드가 값을 넣는다.
// 새 글자를 쓰면 빌드할 때 폰트 아틀라스에 저절로 들어간다 (Editor/DefaultFontSetup).
// 조작 안내 글자는 TutorialData, 면 · 조합 효과 이름은 FaceData · PairEffectData에 있다.
[CreateAssetMenu(fileName = "TextData", menuName = "Scriptable Objects/TextData")]
public class TextData : ScriptableObject
{
    [Header("판 결과 (램프 아래 패널)")]
    public string runCleared = "클리어!";
    public string runFailed = "쓰러졌습니다";
    [Tooltip("{0} 도달 웨이브 · {1} 분 · {2} 초(두 자리)")]
    public string runSummaryFormat = "<size=50%>웨이브 {0} · {1}:{2:00}</size>";
    public string restartHint = "<size=40%><color=#A6A6B3>Enter  다시 시작</color></size>";
    [Tooltip("{0} 클리어한 웨이브 · {1} 회복량")]
    public string waveClearedFormat = "웨이브 {0} 클리어!\n<size=50%>체력 +{1}</size>";

    [Header("왼쪽 위 웨이브")]
    [Tooltip("{0} 지금 웨이브 · {1} 전체 웨이브 수")]
    public string waveFormat = "웨이브 {0} / {1}";
    [Tooltip("{0} 남은 적 수")]
    public string remainFormat = "남은 적 {0}";
    public string beforeFirstWave = "조작 연습 중";

    [Header("왼쪽 아래 체력 · 위쪽 램프")]
    public string barrierSuffix = "   + 보호막";
    [Tooltip("{0} 남은 초")]
    public string jackpotLockFormat = "잭팟!  정산 중 {0}초";

    [Header("가운데 아래 배너")]
    [Tooltip("{0} 조합 효과 이름")]
    public string pairBreakBannerFormat = "SEVEN BREAK!  <size=70%>{0}</size>";
    public string jackpotBanner = "JACKPOT!  <size=70%>짝 새로 뽑기</size>";
    public string feverBanner = "FEVER!  <size=70%>빠른 스윙 · 강한 해머</size>";

    [Header("오른쪽 위 면 효과 표")]
    [Tooltip("{0} 면 이름 · {1} 설명")]
    public string faceGuideRowFormat = "<b>{0}</b><pos=92><color=#A6A6B3><size=20>{1}</size></color>";

    [Header("일시정지 화면 테스트 설정 (PlaytestTools)")]
    [Tooltip("{0} 화면 세로 (m) · {1} 스윙 쿨다운 (초)")]
    public string playtestSettingsFormat = "<color=#FFCC33><b>1</b></color>   화면 세로  {0}m\n<color=#FFCC33><b>2</b></color>   스윙 쿨다운  {1:0.0}초";
    [Tooltip("에디터 · 개발 빌드에만 보임. {0} 무적 켜짐 · 꺼짐")]
    public string devKeysFormat = "<size=80%><color=#A6A6B3>F1 웨이브 넘기기 · F2 무적 {0} · F3 환호 가득 · F4 잭팟</color></size>";
    public string devOn = "켜짐";
    public string devOff = "꺼짐";
}
