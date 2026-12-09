using System;
using UnityEngine;

// 플레이어 주사위 상태 보관 (계산은 Dice, 표시는 CrossNetView가 담당)
public class PlayerDice : MonoBehaviour
{
    public DiceFaces Faces { get; private set; } = Dice.Start;

    // 굴릴 때마다 알림. 발밑 십자(CrossNetView)가 받아서 숫자를 갱신한다
    public event Action<DiceFaces> OnRolled;

    // PlayerController가 방향키 입력으로 호출. 위 (0,1) 아래 (0,-1) 오른쪽 (1,0) 왼쪽 (-1,0)
    public void Roll(Vector2Int dir)
    {
        Faces = Dice.Roll(Faces, dir);
        Debug.Log($"Roll {dir} → {Faces.Center}");

        if (OnRolled != null)
            OnRolled(Faces);
    }
}
