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
    [Tooltip("{0} 클리어한 웨이브 · {1} 회복량 · {2} 클리어 칩")]
    public string waveClearedFormat = "웨이브 {0} 클리어!\n<size=50%>체력 +{1} · 칩 +{2}</size>";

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

    [Header("칩 (체력 패널 위 · 처치한 적 머리 위)")]
    [Tooltip("{0} 가진 칩")]
    public string chipsFormat = "칩  <color=#FFCC33><b>{0}</b></color>";
    [Tooltip("{0} 처치 칩")]
    public string chipNumberFormat = "+{0}";

    [Header("각인소 (Canvas/HUD_Shop)")]
    public string shopTitle = "각인소";
    [Tooltip("{0} 각인 이름 · {1} 설명")]
    public string shopInfoFormat = "<b>{0}</b>   <color=#C8C8D2><size=80%>{1}</size></color>";
    [Tooltip("{0} 가격")]
    public string shopPriceFormat = "{0} 칩";
    [Tooltip("{0} 가격 (칩이 모자람)")]
    public string shopPriceShortFormat = "<color=#FF7070>{0} 칩</color>";
    public string shopBought = "산 것";
    public string shopHealthFull = "체력 가득";
    public string shopPotionTarget = "회복";
    public string shopPotionName = "회복약";
    [Tooltip("{0} 회복량")]
    public string shopPotionDescription = "체력 +{0} · 방문당 1번";
    [Tooltip("{0} 산 각인 이름들")]
    public string shopOwnedFormat = "가진 각인   <color=#FFCC33>{0}</color>";
    public string shopOwnedSeparator = " · ";
    public string shopOwnedNone = "가진 각인   <color=#A6A6B3>없음</color>";
    public string shopHint = "<color=#FFCC33><b>1 ~ 5</b></color>  사기      <color=#FFCC33><b>Enter</b></color>  다음 웨이브";
    public string shopNext = "다음 웨이브";

    [Header("가운데 아래 배너")]
    [Tooltip("{0} 조합 효과 이름")]
    public string pairBreakBannerFormat = "SEVEN BREAK!  <size=70%>{0}</size>";
    public string jackpotBanner = "JACKPOT!  <size=70%>짝 새로 뽑기</size>";
    public string feverBanner = "FEVER!  <size=70%>빠른 스윙 · 강한 해머</size>";

    [Header("오른쪽 위 면 효과 표")]
    [Tooltip("{0} 면 이름 · {1} 설명")]
    public string faceGuideRowFormat = "<b>{0}</b><pos=92><color=#A6A6B3><size=20>{1}</size></color>";

    [Tooltip("{0} 각인으로 바뀐 수치")]
    public string engravedValueFormat = "<color=#FFCC33><b>{0}</b></color>";

    [Header("일시정지 화면 테스트 설정 (PlaytestTools)")]
    [Tooltip("{0} 화면 세로 (m) · {1} 스윙 쿨다운 (초)")]
    public string playtestSettingsFormat = "<color=#FFCC33><b>1</b></color>   화면 세로  {0}m\n<color=#FFCC33><b>2</b></color>   스윙 쿨다운  {1:0.0}초";
    [Tooltip("에디터 · 개발 빌드에만 보임. {0} 무적 켜짐 · 꺼짐")]
    public string devKeysFormat = "<size=80%><color=#A6A6B3>F1 웨이브 넘기기 · F2 무적 {0} · F3 환호 가득 · F4 잭팟 · F5 칩 +100</color></size>";
    public string devOn = "켜짐";
    public string devOff = "꺼짐";
}
