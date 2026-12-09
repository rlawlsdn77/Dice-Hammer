using UnityEngine;

// 조합 관련 타입과 판정을 이 파일에 모아 둔다 (기획서 3-5)

// 램프 칸 = 역할 (0 광역 공격 · 1 제어 · 2 방어·버프)
public enum PairRole { Attack, Control, Support }

// 조합 효과 8종 (기획서 3-5, 4-2)
public enum PairEffectType { ChainBlast, LightningStorm, ChipRain, WallSlam, MarkAll, ShockBarrier, FreeSpin, DoubleDown }

// 십자 칸 안내 (기획서 3-3): 금색 = 지금 치면 조합 완성, 은색 = 치면 다음 십자에 금색 칸이 생김
public enum CellMark { None, Gold, Silver }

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

    // 합 7이면 배너 "SEVEN BREAK!", 아니면 "COMBO!"
    public bool IsSevenSum => pipA + pipB == 7;
}

// 조합 판정 · 램프 · 잭팟 · 새 조합 추첨. MonoBehaviour가 아닌 일반 클래스 (PlayerDice가 만들어서 보관할 예정)
public class PairTracker
{
    private PairConfig config;
    private DicePair[] pairs = new DicePair[3];   // 칸 순서 = PairRole
    private bool[] isLampOn = new bool[3];

    public int PreviousPip { get; private set; }          // 1타 전에 친 면 (= 지금 가운데)
    public int PreviousPreviousPip { get; private set; }  // 2타 전에 친 면. 0이면 기록 없음
    public float LockRemainTime { get; private set; }     // 0보다 크면 잭팟 후 정산 중
    public int Cycle { get; private set; }                // 0 = 첫 사이클 (합 7 짝)

    public bool IsLocked => LockRemainTime > 0f;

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

    // 판 시작. 시작 가운데 면을 '직전에 친 면'으로 친다 (기획서 3-3 규칙 5)
    public void Reset(int startCenterPip)
    {
        PreviousPip = startCenterPip;
        PreviousPreviousPip = 0;
        LockRemainTime = 0f;
        Cycle = 0;
        TurnOffAllLamps();

        // 첫 사이클: 1·6 연쇄 폭발 · 2·5 벽꽝 · 3·4 감전 보호막
        for (int i = 0; i < pairs.Length; i++)
            pairs[i] = config.firstPairs[i];
    }

    // 매 프레임 호출. 잠금 시간을 줄인다
    public void Tick(float deltaTime)
    {
        if (LockRemainTime > 0f)
            LockRemainTime = Mathf.Max(0f, LockRemainTime - deltaTime);
    }

    // 두 번 전 면 + pip이 꺼진 램프의 짝이면 그 칸 번호, 아니면 -1
    public int FindSlot(int twoAgoPip, int pip)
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

    // 스윙의 첫 타격마다 호출 (헛스윙 포함). 잠금 중에도 기록은 갱신한다.
    // 조합이 터지면 터진 칸 번호, 아니면 -1. 효과 · 배너에는 GetPair가 아니라 brokenPair를 쓴다 (잭팟이면 짝이 다시 뽑히므로)
    public int TryBreak(int currentPip, bool isHit, out DicePair brokenPair, out bool isJackpot)
    {
        brokenPair = new DicePair();
        isJackpot = false;

        int slot = -1;
        if (isHit)
            slot = FindSlot(PreviousPreviousPip, currentPip);

        PreviousPreviousPip = PreviousPip;
        PreviousPip = currentPip;

        if (slot < 0)
            return -1;

        brokenPair = pairs[slot];
        isLampOn[slot] = true;

        // 램프 3개가 다 켜지면 잭팟: 램프 끄고, 잠그고, 새 조합 뽑기
        if (isLampOn[0] && isLampOn[1] && isLampOn[2])
        {
            isJackpot = true;
            TurnOffAllLamps();
            LockRemainTime = config.jackpotLockTime;
            RollPairs();
            Cycle++;
        }
        return slot;
    }

    // 십자 네 칸(Dice.Directions 순서)의 안내를 marks에 채운다.
    // twoAgoPip = 두 번 전 면. 평소에는 PreviousPreviousPip, 스윙 선딜 중(주사위는 굴렀고 기록은 아직)에는 PreviousPip
    // 금색과 은색이 겹치면 금색. 네 칸이 모두 은색이면(합 7 짝처럼 어느 쪽이든 되는 경우) 은색은 그리지 않는다.
    public void GetCellMarks(DiceFaces faces, int twoAgoPip, CellMark[] marks)
    {
        int silverCount = 0;
        foreach (Vector2Int dir in Dice.Directions)
        {
            if (IsSilverCell(faces, dir))
                silverCount++;
        }
        bool showSilver = silverCount < Dice.Directions.Length;

        for (int i = 0; i < Dice.Directions.Length; i++)
        {
            Vector2Int dir = Dice.Directions[i];
            int pip = Dice.FaceAt(faces, dir);

            if (FindSlot(twoAgoPip, pip) >= 0)
                marks[i] = CellMark.Gold;
            else if (showSilver && IsSilverCell(faces, dir))
                marks[i] = CellMark.Silver;
            else
                marks[i] = CellMark.None;
        }
    }

    // 은색 칸: 이 칸을 치면 다음 십자에 금색 칸이 생김. 그때의 두 번 전 면은 지금 가운데다
    private bool IsSilverCell(DiceFaces faces, Vector2Int dir)
    {
        DiceFaces next = Dice.Roll(faces, dir);
        foreach (Vector2Int nextDir in Dice.Directions)
        {
            if (FindSlot(faces.Center, Dice.FaceAt(next, nextDir)) >= 0)
                return true;
        }
        return false;
    }

    private void TurnOffAllLamps()
    {
        for (int i = 0; i < isLampOn.Length; i++)
            isLampOn[i] = false;
    }

    // 면 6개를 섞어서 앞에서부터 2개씩 짝 3개로 나누고(직전과 같은 나눔이면 다시 섞음), 칸마다 효과를 하나씩 뽑는다
    private void RollPairs()
    {
        int[] faces = { 1, 2, 3, 4, 5, 6 };
        Shuffle(faces);
        while (IsSameSplit(faces))
            Shuffle(faces);

        for (int slot = 0; slot < pairs.Length; slot++)
        {
            PairEffectType effect = config.PickEffect((PairRole)slot, pairs[slot].effect);
            pairs[slot] = new DicePair(faces[slot * 2], faces[slot * 2 + 1], effect);
        }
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

    // faces를 2개씩 묶은 3쌍이 지금 pairs와 같은 나눔인지 (칸 순서 무시)
    private bool IsSameSplit(int[] faces)
    {
        for (int i = 0; i < faces.Length; i += 2)
        {
            if (HasPair(faces[i], faces[i + 1]) == false)
                return false;
        }
        return true;
    }

    private bool HasPair(int a, int b)
    {
        foreach (DicePair pair in pairs)
        {
            if (pair.IsPairOf(a, b))
                return true;
        }
        return false;
    }
}
