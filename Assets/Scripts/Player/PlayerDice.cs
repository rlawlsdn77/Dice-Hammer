using System;
using TMPro;
using UnityEngine;

// 플레이어 주사위 상태 보관 (계산은 Dice가 담당)
public class PlayerDice : MonoBehaviour
{
    // DiceFaces 인스턴스 생성 (생성자로 1,2,3 세팅하기)
    public DiceFaces Faces { get; private set; } = new(1, 2, 3);
    public event Action<DiceFaces> OnRolled;   // 발밑 UI 갱신용

    // Faces를 받아서 DiceTexts에 적용한다.
    [SerializeField] private TMP_Text[] DiceTexts;

    public void Roll(Vector2Int dir)
    {
        // PlayerController에서 해당 Roll 함수를 호출
        // 매개변수 dir은 그대로 가져옴
        // DiceFaces 인스턴스 설정값까지 패키징해서 Dice.Roll() 실행
        
        // Center(현재 면) 로그 출력
        // OnRolled 이벤트 실행 (아직 예정)
        Faces = Dice.Roll(Faces, dir);
        Debug.Log($"Roll {dir} → {Faces.Center}");
        OnRolled?.Invoke(Faces);
        
        DiceTexts[0].SetText($"{Faces.Center}");
        DiceTexts[1].SetText($"{Faces.Right}");
        DiceTexts[2].SetText($"{Faces.Up}");
        DiceTexts[3].SetText($"{Faces.Down}");
        DiceTexts[4].SetText($"{Faces.Left}");
    }
    
    
}
