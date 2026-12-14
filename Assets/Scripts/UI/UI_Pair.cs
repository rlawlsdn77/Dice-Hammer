using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 조합 램프 3칸 (화면 위 가운데). 칸마다 램프 원 · 짝 숫자 · 효과 이름을 보여 준다.
// 램프 원은 효과 색 테두리이고, 그 칸의 램프가 켜지면 안쪽 구멍(hole)을 숨겨서 꽉 찬 원이 된다.
// 잭팟 잠금 중에는 패널 아래에 "잭팟! 정산 중 N초"를 띄운다.
public class UI_Pair : MonoBehaviour
{
    // 램프 한 칸에 들어가는 UI
    [System.Serializable]
    public class LampSlot
    {
        public Image ring;           // 램프 원 (효과 색)
        public GameObject hole;      // 램프 원 안쪽의 어두운 원. 램프가 켜지면 숨긴다
        public TMP_Text pairText;    // 짝 숫자 (예: 1·6)
        public TMP_Text effectText;  // 효과 이름 (예: 연쇄 폭발)
    }

    // 효과 이름 (PairEffectType 순서: 연쇄 폭발 · 벽꽝 · 감전 보호막)
    private static readonly string[] EffectNames = { "연쇄 폭발", "벽꽝", "감전 보호막" };

    [Header("램프 칸 3개 (순서 = 램프 칸 순서)")]
    [SerializeField] private LampSlot[] slots;

    [Header("효과 색 (PairEffectType 순서)")]
    [SerializeField] private Color[] effectColors =
    {
        new Color(0.95f, 0.75f, 0.2f),   // 연쇄 폭발: ① 광역 공격 금색
        new Color(0.6f, 0.45f, 0.9f),    // 벽꽝: ② 제어 보라
        new Color(0.55f, 0.9f, 0.25f),   // 감전 보호막: ③ 방어 연두
    };

    [Header("잭팟 잠금 글자 (램프 패널 아래, 잠금 중에만 보임)")]
    [SerializeField] private TMP_Text lockText;

    // 지금 짝 · 켜진 램프 · 잠금은 PlayerDice.PairTracker에서 읽는다
    [SerializeField] private PlayerDice playerDice;

    private int shownLockSeconds;   // 잠금 글자에 지금 쓰여 있는 남은 초. 0이면 숨김

    private void Start()
    {
        ShowLamps();
        lockText.gameObject.SetActive(false);
        // 짝을 새로 뽑거나 램프가 켜지면 다시 그린다
        playerDice.PairTracker.OnChanged += ShowLamps;
    }

    // 잭팟 잠금 남은 시간을 보여 준다. 초가 바뀔 때만 글자를 다시 쓴다 (매 프레임 새 글자를 만들지 않게)
    private void Update()
    {
        PairTracker tracker = playerDice.PairTracker;
        int seconds = 0;
        if (tracker.IsLocked)
            seconds = Mathf.CeilToInt(tracker.LockRemainTime);

        if (seconds == shownLockSeconds)
            return;

        shownLockSeconds = seconds;
        lockText.gameObject.SetActive(seconds > 0);
        if (seconds > 0)
            lockText.SetText("잭팟!  정산 중 " + seconds + "초");
    }

    private void OnDestroy()
    {
        playerDice.PairTracker.OnChanged -= ShowLamps;
    }

    // 조합 효과 이름 · 색 (배너 UI_Banner도 램프와 같은 이름 · 색을 쓴다)
    public string GetEffectName(PairEffectType effect)
    {
        return EffectNames[(int)effect];
    }

    public Color GetEffectColor(PairEffectType effect)
    {
        return effectColors[(int)effect];
    }

    private void ShowLamps()
    {
        PairTracker tracker = playerDice.PairTracker;
        for (int i = 0; i < slots.Length; i++)
        {
            DicePair pair = tracker.GetPair(i);
            int effect = (int)pair.effect;

            slots[i].pairText.SetText(pair.pipA + "·" + pair.pipB);
            slots[i].effectText.SetText(EffectNames[effect]);
            slots[i].ring.color = effectColors[effect];
            slots[i].hole.SetActive(tracker.IsLampOn(i) == false);
        }
    }
}
