using System.Collections.Generic;
using UnityEngine;

// 스윙 동작 · 판정 · 조합. PlayerController가 Swing(방향)으로 시작하고 Tick()으로 매 프레임 진행시킨다.
// 주사위를 굴리고 → 선딜 → 판정 → 후딜. 판정이 끝날 때 조합 판정을 한다 (헛스윙은 기록만 넘김).
public class PlayerSwing : MonoBehaviour
{
    [SerializeField] private SwingConfig swingConfig;

    // 해머의 Animator (Player/Body/Hammer, AC_Hammer). Swing 상태를 재생하면 해머를 휘두른다.
    // 클립(Anim_HammerSwing) 키 시간은 SwingConfig와 같다: 젖힘 0.1초 · 내려찍음 0.15초 · 끝 0.3초. 수치를 바꾸면 클립 키도 옮긴다
    [SerializeField] private Animator hammerAnimator;

    private PlayerController playerController;
    private PlayerDice playerDice;

    private float swingElapsedTime;   // 마지막 스윙 시작 뒤 지난 시간
    private Vector3 swingDirection;   // 이번 스윙의 휘두르는 방향 (월드, 길이 1)
    private int swingPip;             // 이번 스윙으로 친 면
    private bool isWaitingForHitEnd;  // 판정이 끝나면 조합 판정을 해야 하는지
    private List<Enemy> hitEnemies = new List<Enemy>();   // 이번 스윙에 맞은 적 (한 적은 한 번만)

    // 스윙 시작 뒤 스윙 전체 시간이 안 지났으면 스윙 중 (PlayerController가 이동을 느리게 · 방향을 고정)
    public bool IsSwinging => swingElapsedTime < swingConfig.SwingDuration;

    // 스윙 시작 뒤 swingCooldown이 지났으면 다음 스윙을 할 수 있다
    public bool CanSwing => swingElapsedTime >= swingConfig.swingCooldown;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        playerDice = GetComponent<PlayerDice>();

        // 처음에는 바로 휘두를 수 있게 쿨다운이 다 지난 것으로 시작
        swingElapsedTime = swingConfig.swingCooldown;
    }

    // 스윙 진행 (판정 · 조합). PlayerController.UpdateSwing이 매 프레임 부른다
    public void Tick()
    {
        swingElapsedTime += Time.deltaTime;

        // 스윙 시작부터 센 단계 끝 시각
        float windupEnd = swingConfig.windupTime;
        float activeEnd = windupEnd + swingConfig.activeTime;

        // 1. 판정 구간(선딜이 끝나고 판정이 끝날 때까지)에는 부채꼴 안의 적을 모은다
        if (isWaitingForHitEnd && swingElapsedTime >= windupEnd)
            FindHitEnemies();

        // 2. 판정이 끝나는 순간 조합 판정 (적중했을 때만 조합이 터짐, 헛스윙은 기록만 넘김)
        if (isWaitingForHitEnd && swingElapsedTime >= activeEnd)
        {
            isWaitingForHitEnd = false;
            EndHit();
        }
    }

    // 스윙 시작: 그 방향 칸의 면으로 치고 주사위를 굴린다 (그 면이 새 가운데가 됨)
    // PlayerController가 CanSwing일 때 부른다
    public void Swing(Vector2Int dir)
    {
        swingElapsedTime = 0f;
        swingDirection = playerController.Facing;   // 자동 조준을 넣으면 여기서 방향을 고른다
        isWaitingForHitEnd = true;
        hitEnemies.Clear();

        playerDice.Roll(dir);
        swingPip = playerDice.Faces.Center;

        // 해머 휘두르기 애니메이션을 처음부터 재생 (끝나면 컨트롤러가 Idle로 돌림)
        if (hammerAnimator != null)
            hammerAnimator.Play("Swing", 0, 0f);
    }

    // 적 중심이 부채꼴(swingDirection 방향, hitAngle °, 사거리 hitRange m) 안이면 hitEnemies에 더한다
    // 바닥에 그려진 부채꼴과 같은 범위다
    private void FindHitEnemies()
    {
        // 사거리 원에 걸친 콜라이더를 먼저 모은다 (몸만 걸친 적도 잡히므로 아래에서 중심으로 다시 본다)
        Collider[] colliders = Physics.OverlapSphere(transform.position, swingConfig.hitRange);

        foreach (Collider collider in colliders)
        {
            Enemy enemy = collider.GetComponent<Enemy>();
            if (enemy == null || hitEnemies.Contains(enemy))
                continue;

            // 플레이어 → 적 중심 (높이 차이는 무시)
            Vector3 toEnemy = enemy.transform.position - transform.position;
            toEnemy.y = 0f;

            bool isInRange = toEnemy.magnitude <= swingConfig.hitRange;
            bool isInAngle = Vector3.Angle(swingDirection, toEnemy) <= swingConfig.hitAngle * 0.5f;

            if (isInRange && isInAngle)
                hitEnemies.Add(enemy);
        }
    }

    // 판정이 끝났을 때 조합 판정을 한다.
    // 피해 · 조합 효과 · 램프 UI가 생기기 전까지는 결과를 로그로 보여 준다.
    private void EndHit()
    {
        bool isHit = hitEnemies.Count > 0;

        bool isJackpot;
        int slot = playerDice.PairTracker.TryBreak(swingPip, isHit, out isJackpot);

        if (isHit)
            Debug.Log("스윙 " + swingPip + ": 적 " + hitEnemies.Count + "마리 맞음");
        else
            Debug.Log("스윙 " + swingPip + ": 헛스윙");

        if (slot >= 0)
        {
            DicePair pair = playerDice.PairTracker.GetPair(slot);
            Debug.Log("조합! " + pair.pipA + "·" + pair.pipB + " " + pair.effect + " (램프 " + slot + ")");
        }

        if (isJackpot)
            Debug.Log("잭팟! 램프를 끄고 잠금");
    }
}
