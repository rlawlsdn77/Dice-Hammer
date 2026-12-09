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
    // 판 시작: 가운데 1 · 오른쪽 3 · 위 5 (왼쪽 4 · 아래 2) — 기획서 3-3 규칙 5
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

    // 차지 스윙 (기획서 3-6): newCenter를 가운데로 굴린 뒤 네 칸을 시계 방향으로 rotation번(0~3) 돌린다.
    // 무작위 선택(가운데를 뺀 5면 중 하나 · 회전 0~3)은 부르는 쪽이 한다.
    // 실제 굴림과 회전만 쓰므로 항상 진짜 주사위에서 나올 수 있는 배치가 된다.
    public static DiceFaces ShuffleTo(DiceFaces f, int newCenter, int rotation)
    {
        if (newCenter == 7 - f.Center)
        {
            // 바닥 면은 두 번 굴려서 올린다
            f = Roll(f, Vector2Int.up);
            f = Roll(f, Vector2Int.up);
        }
        else if (newCenter != f.Center)
        {
            // 네 칸 중 newCenter가 있는 방향으로 한 번 굴린다
            foreach (Vector2Int dir in Directions)
            {
                if (FaceAt(f, dir) == newCenter)
                {
                    f = Roll(f, dir);
                    break;
                }
            }
        }

        // 시계 방향 1칸: 새 위 = 이전 왼쪽, 새 오른쪽 = 이전 위 (아래 · 왼쪽은 7 - 면으로 따라옴)
        for (int i = 0; i < rotation; i++)
            f = new DiceFaces(f.Center, f.Up, f.Left);

        return f;
    }
}
