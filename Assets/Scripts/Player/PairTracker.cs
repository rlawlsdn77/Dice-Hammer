using UnityEngine;

// 십자 칸 안내 (기획서 3-3): 금색 = 지금 치면 조합 완성, 은색 = 치면 다음 십자에 금색 칸이 생김
public enum CellMark { None, Gold, Silver }

// 조합 판정 · 램프 · 잭팟 · 새 조합 추첨 (기획서 3-5). MonoBehaviour가 아닌 순수 C#
public class PairTracker
{
    private int previousPip;          // 1타 전에 친 면 (= 지금 가운데)
    private int previousPreviousPip;  // 2타 전에 친 면. 0이면 기록 없음
    private readonly DicePair[] pairs = new DicePair[3];   // 칸 순서 = PairRole (0 광역 공격 · 1 제어 · 2 방어·버프)
    private readonly bool[] isLampOn = new bool[3];
    private readonly PairConfig config;
    private readonly System.Random random;
    private float lockRemainTime;     // 0보다 크면 잭팟 후 정산 중

    public bool IsLocked => lockRemainTime > 0f;
    public float LockRemainTime => lockRemainTime;
    public int Cycle { get; private set; }          // 0 = 첫 사이클 (합 7 짝)
    public int PreviousPip => previousPip;
    public int PreviousPreviousPip => previousPreviousPip;
    public DicePair GetPair(int slot) => pairs[slot];
    public bool IsLampOn(int slot) => isLampOn[slot];

    // random은 시드를 고정해 같은 추첨을 재현할 때 넘긴다. 없으면 새로 만든다
    public PairTracker(PairConfig config, System.Random random = null)
    {
        this.config = config;   // jackpotLockTime 8초, firstPairs, 역할별 효과 후보
        this.random = random ?? new System.Random();
    }

    // 판 시작. 시작 가운데 면을 '직전에 친 면'으로 친다 (기획서 3-3 규칙 5)
    public void Reset(int startCenterPip)
    {
        previousPip = startCenterPip;
        previousPreviousPip = 0;
        lockRemainTime = 0f;
        Cycle = 0;
        System.Array.Clear(isLampOn, 0, isLampOn.Length);
        config.firstPairs.CopyTo(pairs, 0);   // 1·6 연쇄 폭발 · 2·5 벽꽝 · 3·4 감전 보호막
    }

    // 매 프레임 호출. 잠금이 끝나는 순간 UI가 새 조합을 공개한다
    public void Tick(float deltaTime)
    {
        if (lockRemainTime > 0f) lockRemainTime = System.Math.Max(0f, lockRemainTime - deltaTime);
    }

    // 두 번 전 면 + pip이 꺼진 램프의 짝이면 그 칸 번호, 아니면 -1 (금색 · 은색 칸 계산에도 씀)
    public int FindSlot(int twoAgoPip, int pip)
    {
        if (twoAgoPip == 0 || IsLocked) return -1;
        for (int i = 0; i < pairs.Length; i++)
        {
            if (pairs[i].IsPairOf(twoAgoPip, pip) && isLampOn[i] == false) return i;
        }
        return -1;
    }

    // 스윙의 첫 타격마다 호출 (헛스윙 포함). 잠금 중에도 기록은 갱신한다.
    // brokenPair는 잭팟으로 짝을 다시 뽑기 전에 저장한 '이번에 터진 짝' (효과 실행 · 배너에 이것을 쓴다)
    public bool TryBreak(int currentPip, bool isHit, out int slot, out DicePair brokenPair, out bool isJackpot)
    {
        slot = isHit ? FindSlot(previousPreviousPip, currentPip) : -1;
        brokenPair = default;
        isJackpot = false;

        previousPreviousPip = previousPip;
        previousPip = currentPip;

        if (slot < 0) return false;

        brokenPair = pairs[slot];
        isLampOn[slot] = true;
        if (isLampOn[0] && isLampOn[1] && isLampOn[2])
        {
            isJackpot = true;
            System.Array.Clear(isLampOn, 0, isLampOn.Length);
            lockRemainTime = config.jackpotLockTime;
            RollPairs();
            Cycle++;
        }
        return true;
    }

    // 금색 칸: 이 칸을 치면 조합 완성.
    // twoAgoPip = 그 타격 기준 두 번 전 면. 평소에는 PreviousPreviousPip, 스윙 선딜 중(주사위는 굴렀고 기록은 아직)에는 PreviousPip
    public bool IsGoldCell(DiceFaces faces, Vector2Int dir, int twoAgoPip)
    {
        return FindSlot(twoAgoPip, Dice.FaceAt(faces, dir)) >= 0;
    }

    // 은색 칸: 이 칸을 치면 다음 십자에 금색 칸이 생김. 그때의 두 번 전 면은 지금 가운데다
    public bool IsSilverCell(DiceFaces faces, Vector2Int dir)
    {
        DiceFaces next = Dice.Roll(faces, dir);
        foreach (Vector2Int nextDir in Dice.Directions)
        {
            if (FindSlot(faces.Center, Dice.FaceAt(next, nextDir)) >= 0) return true;
        }
        return false;
    }

    // 십자 네 칸(Dice.Directions 순서)의 안내를 marks에 채운다.
    // 금색과 은색이 겹치면 금색. 네 칸이 모두 은색이면(합 7 짝처럼 어느 쪽이든 되는 경우) 은색은 그리지 않는다.
    // 스윙 중 은색을 숨기는 것은 그리는 쪽(CrossNetView)이 한다.
    public void GetCellMarks(DiceFaces faces, int twoAgoPip, CellMark[] marks)
    {
        int silverCount = 0;
        for (int i = 0; i < Dice.Directions.Length; i++)
        {
            if (IsSilverCell(faces, Dice.Directions[i])) silverCount++;
        }
        bool isSilverShown = silverCount < Dice.Directions.Length;

        for (int i = 0; i < Dice.Directions.Length; i++)
        {
            Vector2Int dir = Dice.Directions[i];
            if (IsGoldCell(faces, dir, twoAgoPip)) marks[i] = CellMark.Gold;
            else if (isSilverShown && IsSilverCell(faces, dir)) marks[i] = CellMark.Silver;
            else marks[i] = CellMark.None;
        }
    }

    // 면 6개를 짝 3개로 나누고(직전과 같은 배치 제외), 역할마다 효과를 하나씩 뽑는다
    private void RollPairs()
    {
        int[] faces = { 1, 2, 3, 4, 5, 6 };
        do { Shuffle(faces); } while (IsSameSplit(faces));
        for (int slot = 0; slot < pairs.Length; slot++)
        {
            PairEffectType effect = config.PickEffect((PairRole)slot, pairs[slot].effect, random);   // 가능하면 직전과 다른 효과
            pairs[slot] = new DicePair(faces[slot * 2], faces[slot * 2 + 1], effect);
        }
    }

    // 피셔-예이츠 섞기
    private void Shuffle(int[] values)
    {
        for (int i = values.Length - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (values[i], values[j]) = (values[j], values[i]);
        }
    }

    // faces를 앞에서부터 두 개씩 묶은 3쌍이 지금 pairs와 같은 나눔인지 (칸 순서 무시)
    private bool IsSameSplit(int[] faces)
    {
        for (int i = 0; i < faces.Length; i += 2)
        {
            bool isFound = false;
            foreach (DicePair pair in pairs)
            {
                if (pair.IsPairOf(faces[i], faces[i + 1])) isFound = true;
            }
            if (isFound == false) return false;
        }
        return true;
    }
}
