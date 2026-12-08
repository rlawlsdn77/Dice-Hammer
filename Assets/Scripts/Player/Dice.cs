using UnityEngine;

// 주사위 면 데이터 (값만). 3면만 저장 {가운데, 오른쪽, 위}, 반대 면 = 7 - 면
public readonly struct DiceFaces
{
    public readonly int Center, Right, Up;
    public int Left => 7 - Right;
    public int Down => 7 - Up;

    public DiceFaces(int center, int right, int up) { Center = center; Right = right; Up = up; }
}

// 순수 주사위 로직: 면을 받아서 굴린 결과만 반환
public static class Dice
{
    // 판 시작: 가운데 1 · 오른쪽 3 · 위 5 (왼쪽 4 · 아래 2) — 기획서 3-3 규칙 5
    public static readonly DiceFaces Start = new(1, 3, 5);

    // 위 (0,1) 아래 (0,-1) 오른쪽 (1,0) 왼쪽 (-1,0)
    public static DiceFaces Roll(DiceFaces f, Vector2Int dir)
    {
        if (dir.x > 0) return new DiceFaces(f.Right, 7 - f.Center, f.Up);   // 오른쪽
        if (dir.x < 0) return new DiceFaces(f.Left,  f.Center,     f.Up);   // 왼쪽
        if (dir.y > 0) return new DiceFaces(f.Up,    f.Right,      7 - f.Center); // 위
        if (dir.y < 0) return new DiceFaces(f.Down,  f.Right,      f.Center);     // 아래
        return f;   // 입력 없음
    }
}
