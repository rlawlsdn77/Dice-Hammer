using UnityEngine;

// 첫 판 조작 안내의 단계별 글자와 완료 조건 수치.
[CreateAssetMenu(fileName = "TutorialData", menuName = "Scriptable Objects/TutorialData")]
public class TutorialData : ScriptableObject
{
    // 단계 하나의 제목 · 본문
    [System.Serializable]
    public class StepText
    {
        public string title;
        [TextArea(3, 5)] public string body;
    }

    [Header("완료 조건")]
    public float moveGoalDistance = 4f;   // 이동 단계: 이만큼 걸으면 완료 (m)
    public float doneShowTime = 2.5f;     // 마지막 "준비 끝!"을 보여 주는 시간 (초)

    [Header("단계 글자 (TutorialStep 순서: 이동 · 치기 · 대시 · 면 효과 · 조합 · 준비 끝)")]
    [Tooltip("치기 단계 본문의 {0}에 화살표 네 개가 들어간다")]
    public StepText[] steps;

    [Header("치기 단계 화살표 (Dice.Directions 순서: 위 · 오른쪽 · 아래 · 왼쪽)")]
    public string[] arrowNames = { "↑", "→", "↓", "←" };
    public string arrowDoneFormat = "<color=#FFCC33>{0}</color>  ";   // 눌러 본 방향
    public string arrowTodoFormat = "<color=#6B6E78>{0}</color>  ";   // 아직 안 누른 방향
}
