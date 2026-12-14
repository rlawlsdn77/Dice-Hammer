using UnityEngine;

// 주사위 면 데이터 (값만). 3면만 저장 {가운데, 오른쪽, 위}, 반대 면 = 7 - 면
// readonly: 만든 뒤에는 못 바꿈. 바꾸려면 Dice.Roll로 새로 만든다
public struct DiceFaces
{
    public readonly int Center;
    public readonly int Right;
    public readonly int Up;

    public int Left => 7 - Right;
    public int Down => 7 - Up;

    public DiceFaces(int center, int right, int up)
    {
        Center = center;
        Right = right;
        Up = up;
    }
}

// 주사위 굴림 규칙: 면을 받아서 굴린 결과만 돌려준다
public static class Dice
{
    // 판 시작 면: 가운데 1 · 오른쪽 3 · 위 5 (왼쪽 4 · 아래 2)
    public static readonly DiceFaces Start = new DiceFaces(1, 3, 5);

    // 십자 네 칸 순서 (위 · 오른쪽 · 아래 · 왼쪽)
    public static readonly Vector2Int[] Directions =
        { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

    // 위 (0,1) 아래 (0,-1) 오른쪽 (1,0) 왼쪽 (-1,0)
    public static DiceFaces Roll(DiceFaces f, Vector2Int dir)
    {
        if (dir == Vector2Int.right) return new DiceFaces(f.Right, 7 - f.Center, f.Up);
        if (dir == Vector2Int.left)  return new DiceFaces(f.Left,  f.Center,     f.Up);
        if (dir == Vector2Int.up)    return new DiceFaces(f.Up,    f.Right,      7 - f.Center);
        if (dir == Vector2Int.down)  return new DiceFaces(f.Down,  f.Right,      f.Center);
        return f;   // 방향 없음
    }

    // 그 방향 칸의 면 (방향 없음이면 가운데)
    public static int FaceAt(DiceFaces f, Vector2Int dir)
    {
        if (dir == Vector2Int.right) return f.Right;
        if (dir == Vector2Int.left)  return f.Left;
        if (dir == Vector2Int.up)    return f.Up;
        if (dir == Vector2Int.down)  return f.Down;
        return f.Center;
    }
}
