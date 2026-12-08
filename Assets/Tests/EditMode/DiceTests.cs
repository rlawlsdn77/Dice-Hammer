using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// 굴림 규칙 단위 테스트 (기획서 3-3)
public class DiceTests
{
    private static readonly Vector2Int[] Directions =
        { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

    private static int FaceAt(DiceFaces f, Vector2Int dir)
    {
        if (dir == Vector2Int.up) return f.Up;
        if (dir == Vector2Int.right) return f.Right;
        if (dir == Vector2Int.down) return f.Down;
        return f.Left;
    }

    private static (int, int, int) Key(DiceFaces f) => (f.Center, f.Right, f.Up);

    // 시작 상태에서 굴려서 갈 수 있는 모든 상태
    private static List<DiceFaces> AllReachableStates()
    {
        var seen = new HashSet<(int, int, int)> { Key(Dice.Start) };
        var states = new List<DiceFaces> { Dice.Start };
        for (int i = 0; i < states.Count; i++)
        {
            foreach (var dir in Directions)
            {
                var next = Dice.Roll(states[i], dir);
                if (seen.Add(Key(next)))
                    states.Add(next);
            }
        }
        return states;
    }

    [Test]
    public void Start_IsCenter1_Up5_Right3_Down2_Left4()
    {
        var f = Dice.Start;
        Assert.AreEqual(1, f.Center);
        Assert.AreEqual(5, f.Up);
        Assert.AreEqual(3, f.Right);
        Assert.AreEqual(2, f.Down);
        Assert.AreEqual(4, f.Left);
    }

    [Test]
    public void AllReachableStates_AreThe24RealDieOrientations()
    {
        var states = AllReachableStates();
        Assert.AreEqual(24, states.Count);

        foreach (var f in states)
        {
            var faces = new HashSet<int> { f.Center, 7 - f.Center, f.Up, f.Down, f.Left, f.Right };
            Assert.AreEqual(6, faces.Count, $"면 1~6이 한 번씩: {Key(f)}");
            foreach (int face in faces)
                Assert.That(face, Is.InRange(1, 6));
        }
    }

    [Test]
    public void Roll_FollowsCrossRules_InEveryStateAndDirection()
    {
        foreach (var before in AllReachableStates())
        {
            foreach (var dir in Directions)
            {
                var after = Dice.Roll(before, dir);
                string where = $"{Key(before)} {dir}";

                // 1. 고른 칸의 면이 새 가운데
                Assert.AreEqual(FaceAt(before, dir), after.Center, where);
                // 2. 고른 방향 칸에는 이전 가운데의 반대 면, 반대쪽 칸에는 이전 가운데
                Assert.AreEqual(7 - before.Center, FaceAt(after, dir), where);
                Assert.AreEqual(before.Center, FaceAt(after, -dir), where);
                // 3. 가운데 면은 네 칸에 없음 (같은 면 연속 금지가 자동으로 지켜짐)
                foreach (var side in Directions)
                    Assert.AreNotEqual(after.Center, FaceAt(after, side), where);
            }
        }
    }

    [Test]
    public void Roll_WithNoDirection_KeepsFaces()
    {
        Assert.AreEqual(Key(Dice.Start), Key(Dice.Roll(Dice.Start, Vector2Int.zero)));
    }
}
