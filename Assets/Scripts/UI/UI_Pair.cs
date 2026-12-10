using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

// 지금 짝 3개를 글자로 보여 주는 임시 UI. 램프 UI(PairLampView)를 만들면 정리한다.
public class UI_Pair : MonoBehaviour
{
    [Header("Pair 짝 시각화 UI")]
    [FormerlySerializedAs("Pair_1")] [SerializeField] private TMP_Text pair1Text;
    [FormerlySerializedAs("Pair_2")] [SerializeField] private TMP_Text pair2Text;
    [FormerlySerializedAs("Pair_3")] [SerializeField] private TMP_Text pair3Text;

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
        pair1Text.SetText($"1번 짝 : {tracker.GetPair(0).pipA} / {tracker.GetPair(0).pipB}");
        pair2Text.SetText($"2번 짝 : {tracker.GetPair(1).pipA} / {tracker.GetPair(1).pipB}");
        pair3Text.SetText($"3번 짝 : {tracker.GetPair(2).pipA} / {tracker.GetPair(2).pipB}");
    }
}
