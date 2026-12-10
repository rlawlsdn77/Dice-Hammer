using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class UI_Pair : MonoBehaviour
{
    [Header("Pair 짝 시각화 UI")]
    [SerializeField] private TMP_Text Pair_1;
    [SerializeField] private TMP_Text Pair_2;
    [SerializeField] private TMP_Text Pair_3;

    // 지금 짝은 판 시작 · 잭팟 때 바뀌므로 PlayerDice.PairTracker에서 읽는다
    [SerializeField] private PlayerDice playerDice;

    private void Start()
    {
        ShowPairs();
        // 짝을 새로 뽑으면 다시 그린다
        playerDice.PairTracker.OnPairsRolled += ShowPairs;
    }

    private void OnDestroy()
    {
        playerDice.PairTracker.OnPairsRolled -= ShowPairs;
    }

    private void ShowPairs()
    {
        PairTracker tracker = playerDice.PairTracker;
        Pair_1.SetText($"1번 짝 : {tracker.GetPair(0).pipA} / {tracker.GetPair(0).pipB}");
        Pair_2.SetText($"2번 짝 : {tracker.GetPair(1).pipA} / {tracker.GetPair(1).pipB}");
        Pair_3.SetText($"3번 짝 : {tracker.GetPair(2).pipA} / {tracker.GetPair(2).pipB}");
    }


    private void Update()
    {
        if (Keyboard.current.f5Key.wasPressedThisFrame)
        {
            for (int i = 0; i < 3; i++)
            {
                DicePair pair = playerDice.PairTracker.GetPair(i);
                Debug.Log($"현재 짝은 {pair.pipA}, {pair.pipB} 입니다.");
            }
        }
    }
}
