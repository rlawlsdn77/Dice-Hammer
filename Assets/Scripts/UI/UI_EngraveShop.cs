using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 각인소 (기획서 3-9). 웨이브 사이에 RunManager가 Open으로 연다 (시간 멈춤).
// 안 산 각인 중 무작위 shopSlotCount개 + 회복약(방문당 1번). 숫자 키(또는 클릭)로 사고, Enter(또는 버튼)로 닫으면 다음 웨이브.
// 각인 이름 · 설명 · 색은 EngravingData, 가격 · 진열 수는 EconomyConfig, 글자는 TextData.
// 화면은 편집 중에 만들어 둔 Canvas/HUD_Shop, 바뀌지 않는 글자(제목 · 안내 · 버튼)도 편집 중에 채운다 (Bake).
public class UI_EngraveShop : MonoBehaviour, IBakeable
{
    // 진열 칸 하나 (각인 칸 shopSlotCount개 + 마지막 회복약 칸)
    [Serializable]
    public class Slot
    {
        public GameObject root;
        public Button button;
        public CanvasGroup group;     // 산 칸 · 못 사는 칸은 흐리게
        public Image colorBox;        // 대상 색 상자 (면 색 · 조합 효과 색)
        public TMP_Text keyText;      // 숫자 키
        public TMP_Text targetText;   // 대상 (1 표식 등)
        public TMP_Text infoText;     // 이름 + 설명
        public TMP_Text priceText;    // 가격 · 산 것
    }

    [SerializeField] private TextData textData;
    [SerializeField] private EconomyConfig economyConfig;
    [SerializeField] private PlayerEngravings engravings;
    [SerializeField] private ChipWallet wallet;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerConfig playerConfig;     // 최대 체력 (가득이면 회복약 못 삼)
    [SerializeField] private RunManager runManager;         // 일시정지 중에는 키를 안 받음

    [Header("화면 (Canvas/HUD_Shop, 평소 꺼짐)")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private TMP_Text nextText;
    [SerializeField] private TMP_Text chipsText;
    [SerializeField] private TMP_Text ownedText;
    [SerializeField] private Slot[] slots;                  // 각인 칸 shopSlotCount개 + 회복약 칸
    [SerializeField] private Button nextButton;

    private readonly List<EngravingData> stock = new List<EngravingData>();      // 이번 방문 진열
    private readonly List<EngravingData> candidates = new List<EngravingData>(); // 뽑기용 (매번 새로 만들지 않게)
    private bool isPotionBought;

    public bool IsOpen { get; private set; }

    // 각인을 살 때마다 (플레이 기록)
    public event Action<EngravingData> OnEngravingBought;

    // 편집 중: 바뀌지 않는 글자
    public void Bake()
    {
#if UNITY_EDITOR
        BakeUtility.SetText(titleText, textData.shopTitle);
        BakeUtility.SetText(hintText, textData.shopHint);
        BakeUtility.SetText(nextText, textData.shopNext);
#endif
    }

    private void Awake()
    {
        panel.SetActive(false);
        for (int i = 0; i < slots.Length; i++)
        {
            int index = i;
            slots[i].button.onClick.AddListener(() => TryBuy(index));
        }
        nextButton.onClick.AddListener(Close);
    }

    // 각인소를 연다: 안 산 각인 중 무작위 진열 + 회복약
    public void Open()
    {
        RollStock();
        isPotionBought = false;
        IsOpen = true;
        panel.SetActive(true);
        Refresh();
    }

    private void Close()
    {
        if (IsOpen == false)
            return;
        IsOpen = false;
        panel.SetActive(false);
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (IsOpen == false || keyboard == null || runManager.IsPaused)
            return;

        for (int i = 0; i < slots.Length; i++)
        {
            if (keyboard[Key.Digit1 + i].wasPressedThisFrame || keyboard[Key.Numpad1 + i].wasPressedThisFrame)
                TryBuy(i);
        }

        if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
            Close();
    }

    // 안 산 각인을 섞어서 앞의 shopSlotCount개
    private void RollStock()
    {
        candidates.Clear();
        foreach (EngravingData engraving in economyConfig.engravings)
        {
            if (engravings.Has(engraving) == false)
                candidates.Add(engraving);
        }

        stock.Clear();
        int count = Mathf.Min(economyConfig.shopSlotCount, candidates.Count);
        for (int i = 0; i < count; i++)
        {
            int pick = UnityEngine.Random.Range(i, candidates.Count);
            (candidates[i], candidates[pick]) = (candidates[pick], candidates[i]);
            stock.Add(candidates[i]);
        }
    }

    private bool IsPotionSlot(int index) => index == slots.Length - 1;

    private void TryBuy(int index)
    {
        if (IsOpen == false || runManager.IsPaused)
            return;

        if (IsPotionSlot(index))
        {
            if (CanBuyPotion() && wallet.TrySpend(economyConfig.potionPrice))
            {
                playerHealth.Heal(economyConfig.potionHeal);
                isPotionBought = true;
            }
        }
        else if (index < stock.Count)
        {
            EngravingData engraving = stock[index];
            if (engravings.Has(engraving) == false && wallet.TrySpend(economyConfig.engravePrice))
            {
                engravings.Add(engraving);
                OnEngravingBought?.Invoke(engraving);
            }
        }

        Refresh();
    }

    private bool CanBuyPotion()
    {
        return isPotionBought == false && playerHealth.Health < playerConfig.maxHealth;
    }

    // 칩 · 칸 · 산 각인 목록을 다시 쓴다 (열 때와 살 때만)
    private void Refresh()
    {
        chipsText.SetText(textData.chipsFormat, wallet.Chips);

        for (int i = 0; i < slots.Length; i++)
        {
            Slot slot = slots[i];
            slot.keyText.SetText("{0}", i + 1);

            if (IsPotionSlot(i))
            {
                RefreshPotionSlot(slot);
                continue;
            }

            bool hasStock = i < stock.Count;
            slot.root.SetActive(hasStock);
            if (hasStock == false)
                continue;

            EngravingData engraving = stock[i];
            engravings.Preview(engraving, out float before, out float after);
            slot.colorBox.color = engraving.color;
            slot.targetText.SetText(engraving.targetName);
            slot.infoText.SetText(string.Format(textData.shopInfoFormat, engraving.displayName, string.Format(engraving.description, before, after)));

            bool isBought = engravings.Has(engraving);
            bool canAfford = wallet.Chips >= economyConfig.engravePrice;
            SetPrice(slot, economyConfig.engravePrice, isBought, canAfford);
        }

        // 산 각인 이름 (산 순서)
        if (engravings.Owned.Count == 0)
        {
            ownedText.SetText(textData.shopOwnedNone);
        }
        else
        {
            string names = engravings.Owned[0].displayName;
            for (int i = 1; i < engravings.Owned.Count; i++)
                names = names + textData.shopOwnedSeparator + engravings.Owned[i].displayName;
            ownedText.SetText(string.Format(textData.shopOwnedFormat, names));
        }
    }

    private void RefreshPotionSlot(Slot slot)
    {
        slot.targetText.SetText(textData.shopPotionTarget);
        slot.infoText.SetText(string.Format(textData.shopInfoFormat, textData.shopPotionName, string.Format(textData.shopPotionDescription, economyConfig.potionHeal)));

        bool isFull = playerHealth.Health >= playerConfig.maxHealth;
        bool canAfford = wallet.Chips >= economyConfig.potionPrice && isFull == false;
        SetPrice(slot, economyConfig.potionPrice, isPotionBought, canAfford);
        if (isPotionBought == false && isFull)
            slot.priceText.SetText(textData.shopHealthFull);
    }

    // 가격 글자 · 흐림. 산 칸은 "산 것", 칩이 모자라면 가격을 빨갛게
    private void SetPrice(Slot slot, int price, bool isBought, bool canAfford)
    {
        if (isBought)
        {
            slot.priceText.SetText(textData.shopBought);
            slot.group.alpha = 0.4f;
            slot.button.interactable = false;
            return;
        }

        slot.priceText.SetText(canAfford ? textData.shopPriceFormat : textData.shopPriceShortFormat, price);
        slot.group.alpha = canAfford ? 1f : 0.6f;
        slot.button.interactable = canAfford;
    }
}
