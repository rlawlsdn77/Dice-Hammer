using TMPro;
using UnityEngine;

// 피해 숫자 하나. UI_DamageNumbers가 Play로 띄우면 올라가며 뒤쪽 절반 동안 흐려지다가 스스로 꺼진다.
// 카메라(CameraFollow.LateUpdate)가 움직인 뒤에 화면 위치를 정해야 떨리지 않아서 늦게 돈다.
[DefaultExecutionOrder(100)]
public class DamageNumber : MonoBehaviour
{
    private RectTransform rectTransform;
    private TMP_Text text;

    private UI_DamageNumbers owner;
    private Vector3 startPosition;   // 시작 월드 자리
    private float elapsedTime;       // 띄운 뒤 지난 시간 (히트스톱 · 일시정지 중에는 멈춤)

    private void Awake()
    {
        rectTransform = (RectTransform)transform;
        text = GetComponent<TMP_Text>();
    }

    // format = 숫자 자리 {0}가 있는 글자 (피해 "{0}", 칩 "+{0}")
    public void Play(UI_DamageNumbers newOwner, Vector3 position, string format, int value, Color color, float scale)
    {
        owner = newOwner;
        startPosition = position;
        elapsedTime = 0f;

        gameObject.SetActive(true);   // 꺼져 있던 동안 Awake가 안 불렸을 수 있어서 먼저 켠다
        text.SetText(format, value);
        text.color = color;
        rectTransform.localScale = new Vector3(scale, scale, 1f);
        Follow();
    }

    private void LateUpdate()
    {
        elapsedTime += Time.deltaTime;
        if (elapsedTime >= owner.Config.damageNumberTime)
        {
            gameObject.SetActive(false);
            return;
        }
        Follow();
    }

    // 올라간 월드 자리에 맞춰 화면 위치를 정하고, 뒤쪽 절반 동안 흐리게 한다
    private void Follow()
    {
        FeedbackConfig config = owner.Config;
        float progress = elapsedTime / config.damageNumberTime;   // 0 = 막 띄움, 1 = 끝

        Vector3 position = startPosition + Vector3.up * (config.damageNumberRise * progress);
        rectTransform.anchoredPosition = owner.WorldToPanel(position);

        float alpha = 1f;
        if (progress > 0.5f)
            alpha = 1f - (progress - 0.5f) * 2f;
        text.alpha = alpha;
    }
}
