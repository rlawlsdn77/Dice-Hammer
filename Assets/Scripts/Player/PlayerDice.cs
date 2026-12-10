using System;
using UnityEngine;

// 플레이어 주사위 상태 · 조합 기록 보관 (계산은 Dice · PairTracker, 표시는 CrossNetView가 담당)
public class PlayerDice : MonoBehaviour
{
    [SerializeField] private PairConfig pairConfig;

    public DiceFaces Faces { get; private set; } = Dice.Start;

    // 조합 판정 · 램프 · 잭팟. PlayerSwing이 판정이 끝날 때 TryBreak를 부른다
    public PairTracker PairTracker { get; private set; }

    // 굴릴 때마다 알림. 발밑 십자(CrossNetView)가 받아서 숫자를 갱신한다
    public event Action<DiceFaces> OnRolled;

    private void Awake()
    {
        // 시작 가운데 면을 '직전에 친 면'으로 친다
        PairTracker = new PairTracker(pairConfig);
        PairTracker.Reset(Faces.Center);
    }

    private void Update()
    {
        // 잭팟 뒤 잠금 시간을 줄인다
        PairTracker.Tick(Time.deltaTime);
    }

    // PlayerSwing이 스윙을 시작할 때 호출. 위 (0,1) 아래 (0,-1) 오른쪽 (1,0) 왼쪽 (-1,0)
    public void Roll(Vector2Int dir)
    {
        Faces = Dice.Roll(Faces, dir);

        if (OnRolled != null)
            OnRolled(Faces);
    }
}
