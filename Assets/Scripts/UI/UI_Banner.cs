using TMPro;
using UnityEngine;

// 화면 가운데 아래 배너. 조합(SEVEN BREAK!) · 잭팟 · 피버가 시작될 때 잠깐 띄운다.
// 새 배너가 오면 앞 배너를 바로 바꾼다 (잭팟이 조합 배너를 덮어씀).
public class UI_Banner : MonoBehaviour
{
    // 배너를 보여 주는 시간 (초)
    private const float ShowTime = 1f;

    [SerializeField] private GameObject panel;       // 배너 패널 (Canvas/HUD_Banner, 평소 꺼짐)
    [SerializeField] private TMP_Text bannerText;
    [SerializeField] private UI_Pair uiPair;         // 조합 효과 이름 · 색 (램프와 같게)
    [SerializeField] private Color jackpotColor = new Color(1f, 0.8f, 0.1f);

    private float remainTime;   // 0보다 크면 보여 주는 중

    private void Start()
    {
        panel.SetActive(false);
    }

    private void Update()
    {
        if (remainTime <= 0f)
            return;

        remainTime -= Time.deltaTime;
        if (remainTime <= 0f)
            panel.SetActive(false);
    }

    // 조합이 터졌을 때: "SEVEN BREAK!  연쇄 폭발" (효과 색)
    public void ShowPairBreak(PairEffectType effect)
    {
        Show("SEVEN BREAK!  <size=70%>" + uiPair.GetEffectName(effect) + "</size>", uiPair.GetEffectColor(effect));
    }

    // 잭팟: 램프가 다 켜져서 짝을 새로 뽑았을 때
    public void ShowJackpot()
    {
        Show("JACKPOT!  <size=70%>짝 새로 뽑기</size>", jackpotColor);
    }

    private void Show(string text, Color color)
    {
        bannerText.SetText("<b>" + text + "</b>");
        bannerText.color = color;
        panel.SetActive(true);
        remainTime = ShowTime;
    }
}
