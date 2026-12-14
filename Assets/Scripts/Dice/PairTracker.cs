using System;
using UnityEngine;
using Random = UnityEngine.Random;

// 조합 관련 타입과 판정을 이 파일에 모아 둔다

// 조합 효과 (램프 칸마다 하나: ① 연쇄 폭발 · ② 벽꽝 · ③ 감전 보호막)
public enum PairEffectType { ChainBlast, WallSlam, ShockBarrier }

// 조합 1개 = 짝(면 2개) + 효과 1개. 램프 한 칸에 걸린다
[System.Serializable]
public struct DicePair
{
    public int pipA;
    public int pipB;
    public PairEffectType effect;

    public DicePair(int pipA, int pipB, PairEffectType effect)
    {
        this.pipA = pipA;
        this.pipB = pipB;
        this.effect = effect;
    }

    // 순서 상관없이 a · b가 이 짝인지
    public bool IsPairOf(int a, int b)
    {
        if (pipA == a && pipB == b) return true;
        if (pipA == b && pipB == a) return true;
        return false;
    }
}

// 조합 판정 · 램프 · 잭팟.
// 짝 3개는 판 시작 · 잭팟 때 무작위로 새로 뽑고(합 7 짝도 나올 수 있음), 램프 3칸이 다 켜지면 잭팟으로 램프를 끄고 잠시 잠근다.
public class PairTracker
{
    private PairConfig config;
    private DicePair[] pairs = new DicePair[3];   // 지금 짝. 칸 순서 = 램프 칸 순서
    private bool[] isLampOn = new bool[3];
    private int previousPreviousPip;                      // 2타 전에 친 면. 0이면 기록 없음

    public int PreviousPip { get; private set; }          // 1타 전에 친 면
    public float LockRemainTime { get; private set; }     // 0보다 크면 잭팟 후 잠금 중

    public bool IsLocked => LockRemainTime > 0f;

    // 짝을 새로 뽑거나 램프가 켜질 때마다 알림. 램프 UI가 받아서 다시 그린다
    public event Action OnChanged;

    public PairTracker(PairConfig config)
    {
        this.config = config;
    }

    public DicePair GetPair(int slot)
    {
        return pairs[slot];
    }

    public bool IsLampOn(int slot)
    {
        return isLampOn[slot];
    }

    // 판 시작. 짝을 뽑고, 시작 가운데 면을 '직전에 친 면'으로 친다
    public void Reset(int startCenterPip)
    {
        PreviousPip = startCenterPip;
        previousPreviousPip = 0;
        LockRemainTime = 0f;
        TurnOffAllLamps();
        RollPairs();
    }

    // 매 프레임 호출. 잠금 시간을 줄인다
    public void Tick(float deltaTime)
    {
        if (LockRemainTime > 0f)
            LockRemainTime = Mathf.Max(0f, LockRemainTime - deltaTime);
    }

    // 두 번 전 면 + pip이 꺼진 램프의 짝이면 그 칸 번호, 아니면 -1
    private int FindSlot(int twoAgoPip, int pip)
    {
        if (twoAgoPip == 0 || IsLocked)
            return -1;

        for (int i = 0; i < pairs.Length; i++)
        {
            if (pairs[i].IsPairOf(twoAgoPip, pip) && isLampOn[i] == false)
                return i;
        }
        return -1;
    }

    // 스윙마다 판정이 끝날 때 호출 (헛스윙 포함). 잠금 중에도 기록은 갱신한다.
    // 조합이 터지면 터진 칸 번호, 아니면 -1. 램프 3칸이 다 켜졌으면 isJackpot = true
    public int TryBreak(int currentPip, bool isHit, out bool isJackpot)
    {
        isJackpot = false;

        int slot = -1;
        if (isHit)
            slot = FindSlot(previousPreviousPip, currentPip);

        previousPreviousPip = PreviousPip;
        PreviousPip = currentPip;

        if (slot < 0)
            return -1;

        isLampOn[slot] = true;
        OnChanged?.Invoke();

        // 램프 3개가 다 켜지면 잭팟
        if (isLampOn[0] && isLampOn[1] && isLampOn[2])
        {
            isJackpot = true;
            StartJackpot();
        }
        return slot;
    }

    // 테스트용 (개발 키 F4): 램프가 다 켜진 것처럼 바로 잭팟을 낸다. 효과를 낼 칸 번호(무작위)를 돌려준다
    public int ForceJackpotForTest()
    {
        StartJackpot();
        return Random.Range(0, pairs.Length);
    }

    // 잭팟: 램프를 끄고, 잠그고, 짝을 새로 뽑는다 (잠금 동안 새 짝을 읽을 수 있게)
    private void StartJackpot()
    {
        TurnOffAllLamps();
        LockRemainTime = config.jackpotLockTime;
        RollPairs();
    }

    // 금색 칸: 지금 치면 조합이 완성되는 칸. 십자 네 칸(Dice.Directions 순서)을 isGold에 채운다.
    // twoAgoPip = 두 번 전 면. 평소에는 previousPreviousPip, 스윙 시작부터 판정이 끝날 때까지(주사위는 굴렀고 기록은 아직)는 PreviousPip
    public void GetGoldCells(DiceFaces faces, int twoAgoPip, bool[] isGold)
    {
        for (int i = 0; i < Dice.Directions.Length; i++)
        {
            int pip = Dice.FaceAt(faces, Dice.Directions[i]);
            isGold[i] = FindSlot(twoAgoPip, pip) >= 0;
        }
    }

    private void TurnOffAllLamps()
    {
        for (int i = 0; i < isLampOn.Length; i++)
            isLampOn[i] = false;
    }

    // 면 6개를 섞어서 앞에서부터 2개씩 짝 3개로 나눈다. 직전과 같은 나눔이면 다시 섞는다.
    // 효과는 칸마다 고정(PairConfig.lampEffects)
    private void RollPairs()
    {
        int[] faces = { 1, 2, 3, 4, 5, 6 };
        Shuffle(faces);
        while (IsSameSplit(faces))
            Shuffle(faces);

        for (int slot = 0; slot < pairs.Length; slot++)
            pairs[slot] = new DicePair(faces[slot * 2], faces[slot * 2 + 1], config.lampEffects[slot].effectType);

        OnChanged?.Invoke();
    }

    // 배열을 무작위로 섞는다 (뒤에서부터 하나씩 앞쪽 아무 칸과 맞바꿈)
    private void Shuffle(int[] values)
    {
        for (int i = values.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = values[i];
            values[i] = values[j];
            values[j] = temp;
        }
    }

    // faces를 2개씩 묶은 3쌍이 지금 짝과 같은 나눔인지 (칸 순서 · 짝 안의 순서는 무시)
    private bool IsSameSplit(int[] faces)
    {
        for (int i = 0; i < faces.Length; i += 2)
        {
            bool isFound = false;
            foreach (DicePair pair in pairs)
            {
                if (pair.IsPairOf(faces[i], faces[i + 1]))
                    isFound = true;
            }
            if (isFound == false)
                return false;
        }
        return true;
    }
}
