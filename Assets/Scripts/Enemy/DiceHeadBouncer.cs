using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 주사위 머리 경호원 (기획서 3-7). 머리 위 숫자(1~6)가 headChangeTime초마다 바뀌고, 바뀌기 headBlinkTime초 전부터 깜빡인다.
// 머리 숫자와 같은 면으로 직접 치면 일격 (남은 체력만큼 피해). 그 숫자가 십자의 어느 칸에 있는지 보고 그 방향키를 누르면 된다.
// 공격은 칩 경비원처럼 원 예고 → 내려찍기 (반경이 더 큼). 숫자 판은 면 색 (FaceData.faceColor)으로 칠해 십자 칸 색과 맞춘다.
public class DiceHeadBouncer : Enemy
{
    [SerializeField] private FaceData[] faceDatas;      // 면 6개 (색을 pip으로 찾음)
    [SerializeField] private Transform headBadge;       // 머리 위 숫자 판 캔버스 (자식 HeadBadge). 늘 화면을 똑바로 보게 돌린다
    [SerializeField] private Image badgeImage;          // 숫자 판 바탕 (면 색)
    [SerializeField] private TMP_Text badgeText;        // 숫자

    private int headPip;              // 지금 머리 숫자
    private float headElapsedTime;    // 마지막으로 숫자가 바뀐 뒤 지난 시간

    public int HeadPip => headPip;

    protected override void OnSpawned()
    {
        SetHeadPip(Random.Range(1, 7));
        headBadge.gameObject.SetActive(true);
    }

    // 머리 숫자와 같은 면으로 직접 치면 남은 체력만큼 (일격)
    protected override float AdjustDamage(HitInfo hit)
    {
        if (hit.facePip == headPip)
            return Hp;
        return hit.damage;
    }

    // 숫자는 넉백 · 기절 중에도 바뀐다. 판은 체력바처럼 화면을 본다
    protected override void LateUpdate()
    {
        base.LateUpdate();
        if (IsDead)
        {
            headBadge.gameObject.SetActive(false);
            return;
        }

        headBadge.rotation = Camera.main.transform.rotation;

        headElapsedTime += Time.deltaTime;
        if (headElapsedTime >= enemyConfig.headChangeTime)
        {
            // 지금과 다른 숫자로 (1~5 중 하나를 뽑아 지금 숫자 이상이면 1을 더함)
            int next = Random.Range(1, 6);
            if (next >= headPip)
                next++;
            SetHeadPip(next);
        }

        // 바뀌기 직전에는 깜빡임 (telegraphBlinkInterval마다)
        float remain = enemyConfig.headChangeTime - headElapsedTime;
        bool isVisible = true;
        if (remain <= enemyConfig.headBlinkTime)
            isVisible = (int)(remain / feedbackConfig.telegraphBlinkInterval) % 2 == 0;
        badgeImage.enabled = isVisible;
        badgeText.enabled = isVisible;
    }

    private void SetHeadPip(int pip)
    {
        headPip = pip;
        headElapsedTime = 0f;
        badgeText.SetText("{0}", pip);
        foreach (FaceData data in faceDatas)
        {
            if (data.pip == pip)
                badgeImage.color = data.faceColor;
        }
    }
}
