using TMPro;
using UnityEngine;

// 왼쪽 아래 체력 패널 위의 칩 수. 칩이 바뀔 때만 다시 쓴다
public class UI_Chips : MonoBehaviour
{
    [SerializeField] private TextData textData;
    [SerializeField] private ChipWallet wallet;
    [SerializeField] private TMP_Text chipsText;

    private void OnEnable()
    {
        wallet.OnChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        wallet.OnChanged -= Refresh;
    }

    private void Refresh()
    {
        chipsText.SetText(textData.chipsFormat, wallet.Chips);
    }
}
