using System;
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

    // 십자 네 칸 순서 (위 · 오른쪽 · 아래 · 왼쪽). PairTracker.GetCellMarks도 이 순서로 채운다
    public static readonly Vector2Int[] Directions =
        { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

    // 위 (0,1) 아래 (0,-1) 오른쪽 (1,0) 왼쪽 (-1,0)
    public static DiceFaces Roll(DiceFaces f, Vector2Int dir)
    {
        if (dir.x > 0) return new DiceFaces(f.Right, 7 - f.Center, f.Up);   // 오른쪽
        if (dir.x < 0) return new DiceFaces(f.Left,  f.Center,     f.Up);   // 왼쪽
        if (dir.y > 0) return new DiceFaces(f.Up,    f.Right,      7 - f.Center); // 위
        if (dir.y < 0) return new DiceFaces(f.Down,  f.Right,      f.Center);     // 아래
        return f;   // 입력 없음
    }

    // 그 방향 칸의 면 (방향 없음이면 가운데)
    public static int FaceAt(DiceFaces f, Vector2Int dir)
    {
        if (dir.x > 0) return f.Right;
        if (dir.x < 0) return f.Left;
        if (dir.y > 0) return f.Up;
        if (dir.y < 0) return f.Down;
        return f.Center;
    }

    // 차지 스윙 (기획서 3-6): newCenter를 가운데로 굴린 뒤 네 칸을 시계 방향으로 rotation번(0~3) 돌린다.
    // 무작위 선택(가운데를 뺀 5면 중 하나 · 회전 0~3)은 부르는 쪽이 한다.
    // 실제 굴림과 세로축 회전만 이어 붙이므로 항상 진짜 주사위에서 나올 수 있는 배치가 된다.
    public static DiceFaces ShuffleTo(DiceFaces f, int newCenter, int rotation)
    {
        if (newCenter < 1 || newCenter > 6)
            throw new ArgumentOutOfRangeException(nameof(newCenter), newCenter, "면은 1~6");

        if (newCenter == 7 - f.Center)
            f = Roll(Roll(f, Vector2Int.up), Vector2Int.up);   // 바닥 면은 두 번 굴려서 올린다
        else if (newCenter != f.Center)
            f = Roll(f, FindDirection(f, newCenter));

        // 시계 방향 1칸: 새 위 = 이전 왼쪽, 새 오른쪽 = 이전 위 (아래 · 왼쪽은 7 - 면으로 따라옴)
        for (int i = 0; i < rotation; i++)
            f = new DiceFaces(f.Center, f.Up, f.Left);
        return f;
    }

    // 네 칸 중 pip이 있는 방향
    private static Vector2Int FindDirection(DiceFaces f, int pip)
    {
        foreach (Vector2Int dir in Directions)
        {
            if (FaceAt(f, dir) == pip) return dir;
        }
        throw new ArgumentException($"{pip}은(는) 네 칸에 없음", nameof(pip));
    }
}
