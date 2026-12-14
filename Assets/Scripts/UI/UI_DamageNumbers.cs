using UnityEngine;

// 적 머리 위 피해 숫자. 화면 HUD 맨 아래층(Canvas 첫 자식)에 미리 만들어 둔 숫자를 꺼내 띄운다 (Bake).
// 처치 칩 = 연두 "+N". 해머 직접 피해 = 흰색, 파생 피해(번개 · 조합 효과 · 벽꽝) = 노란색, 1 표식으로 커진 피해 = 글자가 조금 큼. 색 · 시간 · 크기는 FeedbackConfig.
// 숫자는 월드 자리를 따라 화면 위치를 매 프레임 다시 정하므로 카메라가 움직여도 적 머리 위에 붙어 있다.
public class UI_DamageNumbers : MonoBehaviour, IBakeable
{
    [SerializeField] private FeedbackConfig feedbackConfig;
    [SerializeField] private TextData textData;         // 칩 글자
    [SerializeField] private PrebakedPool numbers;   // 미리 만든 숫자 (자기 자신, Art/Prefab/DamageNumber)
    [SerializeField] private Camera worldCamera;     // 월드 → 화면 위치

    private RectTransform rectTransform;

    public FeedbackConfig Config => feedbackConfig;

    // 편집 중: 숫자를 damageNumberCount개 만들어 둔다
    public void Bake()
    {
#if UNITY_EDITOR
        numbers.Bake(feedbackConfig.damageNumberCount);
#endif
    }

    private void Awake()
    {
        rectTransform = (RectTransform)transform;
    }

    // enemyPosition(적 가운데) 머리 위에 damage를 띄운다. 숫자가 다 쓰이고 있으면 안 띄움
    public void Show(Vector3 enemyPosition, float damage, bool isDerived, bool isMarked)
    {
        GameObject item = numbers.Get();
        if (item == null)
            return;

        Vector2 spread = Random.insideUnitCircle * feedbackConfig.damageNumberSpread;
        Vector3 startPosition = enemyPosition + new Vector3(spread.x, feedbackConfig.damageNumberStartHeight, spread.y);

        Color color = feedbackConfig.directDamageColor;
        if (isDerived)
            color = feedbackConfig.derivedDamageColor;

        float scale = 1f;
        if (isMarked)
            scale = feedbackConfig.markedDamageScale;

        item.GetComponent<DamageNumber>().Play(this, startPosition, "{0}", Mathf.RoundToInt(damage), color, scale);
    }

    // 처치한 적(enemyPosition) 머리 위에 "+칩"을 띄운다 (피해 숫자보다 조금 위, 흩지 않음)
    public void ShowChips(Vector3 enemyPosition, int chips)
    {
        GameObject item = numbers.Get();
        if (item == null)
            return;

        Vector3 startPosition = enemyPosition + Vector3.up * (feedbackConfig.damageNumberStartHeight + feedbackConfig.chipNumberHeight);
        item.GetComponent<DamageNumber>().Play(this, startPosition, textData.chipNumberFormat, chips, feedbackConfig.chipNumberColor, 1f);
    }

    // 월드 자리 → 이 패널 안 위치 (숫자의 anchoredPosition)
    public Vector2 WorldToPanel(Vector3 worldPosition)
    {
        Vector2 screenPoint = worldCamera.WorldToScreenPoint(worldPosition);
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, null, out localPoint);
        return localPoint;
    }
}
