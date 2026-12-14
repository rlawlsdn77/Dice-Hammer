using System.Collections.Generic;
using UnityEngine;

// 스윙 동작 · 판정 · 조합. PlayerController가 Swing(칸 방향, 휘두를 방향)으로 시작하고 Tick()으로 매 프레임 진행시킨다.
// 주사위를 굴리고 → 선딜 → 판정 → 후딜. 판정이 끝날 때 맞은 적에게 면 피해 · 면 효과(FaceEffectRunner)를 주고
// 조합 판정을 해서 터지면 조합 효과(PairEffectRunner)를 낸다 (헛스윙은 기록만 넘김).
public class PlayerSwing : MonoBehaviour
{
    [SerializeField] private SwingConfig swingConfig;
    [SerializeField] private CheerConfig cheerConfig;   // 피버 중 스윙 쿨다운 · 피해 배율
    [SerializeField] private LayerMask hitLayers;   // 판정할 레이어 (Enemy)

    // 면 6개의 수치 (FaceData_1_Mark ~ FaceData_6_Blast). 순서는 상관없고 pip으로 찾는다
    [SerializeField] private FaceData[] faceDatas;
    [SerializeField] private PlayerEngravings engravings;   // 6 폭발 반지름 (각인 화약)

    // 해머의 Animator (Player/Body/Hammer, AC_Hammer). Swing 상태를 재생하면 해머를 휘두른다.
    // 클립 전체 길이는 재생할 때 스윙 전체 시간에 맞춘다. 단계 비율(젖힘 1/3 · 내려찍음 1/2)은 클립 키 그대로라 단계 시간을 따로 바꾸면 키도 옮긴다
    [SerializeField] private Animator hammerAnimator;
    [SerializeField] private AnimationClip hammerSwingClip;   // Anim_HammerSwing (길이를 읽는 데만 씀)

    [SerializeField] private HitFeel hitFeel;   // 맞힌 순간 히트스톱 (Manager/HitFeel)

    private PlayerDice playerDice;
    private FaceEffectRunner faceEffectRunner;
    private PairEffectRunner pairEffectRunner;
    private CheerGauge cheerGauge;

    // 판정 때 OverlapSphere 결과를 담는 버퍼 (매번 새 배열을 만들지 않게). 적 풀 최대 수보다 넉넉히
    private readonly Collider[] overlapBuffer = new Collider[64];

    private float swingElapsedTime;   // 마지막 스윙 시작 뒤 지난 시간
    private Vector3 swingDirection;   // 이번 스윙의 휘두르는 방향 (월드, 길이 1)
    private FaceData swingFace;       // 이번 스윙으로 친 면의 수치
    private bool isWaitingForHitEnd;  // 판정이 끝나면 피해 · 조합 판정을 해야 하는지
    private List<Enemy> hitEnemies = new List<Enemy>();   // 이번 스윙에 맞은 적 (한 적은 한 번만)
    private List<Enemy> testHitEnemies = new List<Enemy>();   // 개발 키 F4 잭팟에 맞을 적 (스윙 중이어도 안 섞이게 따로)
    private float swingCooldown;      // 평소 스윙 쿨다운 (기본 SwingConfig, 테스트 설정으로 바뀔 수 있음)

    // 조합이 터질 때마다 잭팟인지와 함께 알림. 플레이 기록(PlayLog)이 받는다
    public event System.Action<bool> OnPairBreak;

    // 스윙 시작 뒤 스윙 전체 시간이 안 지났으면 스윙 중 (PlayerController가 이동을 느리게 · 방향을 고정)
    public bool IsSwinging => swingElapsedTime < swingConfig.SwingDuration;

    // 스윙 시작 뒤 쿨다운(피버 중에는 더 짧음)이 지났으면 다음 스윙을 할 수 있다
    public bool CanSwing
    {
        get
        {
            if (cheerGauge.IsFever)
                return swingElapsedTime >= cheerConfig.feverSwingCooldown;
            return swingElapsedTime >= swingCooldown;
        }
    }

    private void Awake()
    {
        playerDice = GetComponent<PlayerDice>();
        faceEffectRunner = GetComponent<FaceEffectRunner>();
        pairEffectRunner = GetComponent<PairEffectRunner>();
        cheerGauge = GetComponent<CheerGauge>();

        // 처음에는 바로 휘두를 수 있게 쿨다운이 다 지난 것으로 시작
        swingCooldown = swingConfig.swingCooldown;
        swingElapsedTime = swingCooldown;
    }

    // 평소 스윙 쿨다운을 바꾼다 (일시정지 화면 테스트 설정, PlaytestTools가 부름). 피버 중 쿨다운은 그대로
    public void SetSwingCooldown(float cooldown)
    {
        swingCooldown = cooldown;
    }

    // 테스트용 (개발 키 F4): 바로 잭팟. 지금 조준 방향 부채꼴 안의 적에게 잭팟 칸 효과를 내고 환호 · 히트스톱도 진짜와 같게
    public void ForceJackpotForTest(Vector3 facing)
    {
        Vector3 direction = GetAimDirection(facing);
        testHitEnemies.Clear();
        int count = Physics.OverlapSphereNonAlloc(transform.position, swingConfig.hitRange, overlapBuffer, hitLayers);
        for (int i = 0; i < count; i++)
        {
            if (overlapBuffer[i].TryGetComponent(out Enemy enemy) && enemy.IsDead == false && IsInFan(enemy, direction))
                testHitEnemies.Add(enemy);
        }

        int slot = playerDice.PairTracker.ForceJackpotForTest();
        BreakPair(slot, true, testHitEnemies, direction);
        hitFeel.HitStop(HitFeelLevel.Jackpot);
    }

    // 스윙 진행 (판정 · 피해 · 조합). PlayerController.UpdateSwing이 매 프레임 부른다
    public void Tick()
    {
        swingElapsedTime += Time.deltaTime;

        // 스윙 시작부터 센 단계 끝 시각
        float windupEnd = swingConfig.windupTime;
        float activeEnd = windupEnd + swingConfig.activeTime;

        // 1. 판정 구간(선딜이 끝나고 판정이 끝날 때까지)에는 부채꼴 안의 적을 모은다
        if (isWaitingForHitEnd && swingElapsedTime >= windupEnd)
            FindHitEnemies();

        // 2. 판정이 끝나는 순간 피해 · 조합 판정
        if (isWaitingForHitEnd && swingElapsedTime >= activeEnd)
        {
            isWaitingForHitEnd = false;
            EndHit();
        }
    }

    // 스윙 시작: dir 칸의 면으로 치고 주사위를 굴린다 (그 면이 새 가운데가 됨). facing 방향으로 휘두른다
    // PlayerController가 CanSwing일 때 부른다. 자동 조준을 넣으면 부르는 쪽이 facing을 골라서 넘긴다
    public void Swing(Vector2Int dir, Vector3 facing)
    {
        swingElapsedTime = 0f;
        swingDirection = facing;
        isWaitingForHitEnd = true;
        hitEnemies.Clear();

        // 굴린 뒤 가운데 면 = 이번에 친 면. 그 면의 수치를 찾는다 (faceDatas 순서는 상관없고 pip으로 찾음)
        playerDice.Roll(dir);
        int pip = playerDice.Faces.Center;
        foreach (FaceData data in faceDatas)
        {
            if (data.pip == pip)
                swingFace = data;
        }

        // 해머 휘두르기 애니메이션을 처음부터 재생 (끝나면 컨트롤러가 Idle로 돌림). 클립이 스윙 전체 시간에 끝나게 속도를 맞춘다
        if (hammerAnimator != null)
        {
            if (hammerSwingClip != null)
                hammerAnimator.speed = hammerSwingClip.length / swingConfig.SwingDuration;
            hammerAnimator.Play("Swing", 0, 0f);
        }
    }

    // 자동 조준: 바라보는 방향 ± aimAngle° 안이고 사거리 + 적 반경 + aimExtraRange m 안인 적 중에서
    // 점수(거리 + aimAngleWeight × 각도(라디안), 사거리 밖이면 + aimOutOfRangePenalty)가 가장 낮은 적 쪽 방향.
    // 그런 적이 없으면 바라보는 방향 그대로. PlayerController(휘두를 방향)와 AimPreview(부채꼴 방향)가 같이 쓴다
    public Vector3 GetAimDirection(Vector3 facing)
    {
        float searchRadius = swingConfig.hitRange + swingConfig.aimExtraRange;
        int count = Physics.OverlapSphereNonAlloc(transform.position, searchRadius, overlapBuffer, hitLayers);

        Vector3 bestDirection = facing;
        float bestScore = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            if (overlapBuffer[i].TryGetComponent(out Enemy enemy) == false || enemy.IsDead)
                continue;

            Vector3 toEnemy = GetFlatOffset(transform.position, enemy);
            float distance = toEnemy.magnitude;
            float angle = Vector3.Angle(facing, toEnemy);
            if (distance < 0.01f || angle > swingConfig.aimAngle || distance > searchRadius + enemy.Radius)
                continue;

            float score = distance + swingConfig.aimAngleWeight * angle * Mathf.Deg2Rad;
            if (distance > swingConfig.hitRange + enemy.Radius)
                score = score + swingConfig.aimOutOfRangePenalty;

            if (score < bestScore)
            {
                bestScore = score;
                bestDirection = toEnemy.normalized;
            }
        }
        return bestDirection;
    }

    // direction 방향으로 지금 휘두르면 부채꼴에 걸치는 적이 있는지 (AimPreview가 부채꼴 색을 바꿀 때 씀)
    public bool HasEnemyInFan(Vector3 direction)
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, swingConfig.hitRange, overlapBuffer, hitLayers);
        for (int i = 0; i < count; i++)
        {
            if (overlapBuffer[i].TryGetComponent(out Enemy enemy) && enemy.IsDead == false && IsInFan(enemy, direction))
                return true;
        }
        return false;
    }

    // 적 몸이 판정 범위에 걸치면 hitEnemies에 더한다
    // 부채꼴(swingDirection 방향)은 IsInFan, 6 폭발만 부채꼴 대신 정면 blastOffset m 지점을 가운데로 한 반지름 blastRadius m 원
    private void FindHitEnemies()
    {
        bool isBlast = swingFace.faceType == FaceType.Blast;

        // 판정 원의 가운데 · 반지름 (부채꼴은 플레이어 자리 · 사거리)
        Vector3 center = transform.position;
        float radius = swingConfig.hitRange;
        if (isBlast)
        {
            center = transform.position + swingDirection * swingFace.blastOffset;
            radius = engravings.Get(EngravingStat.BlastRadius);
        }

        // 판정 원에 몸이 걸친 적 콜라이더를 먼저 모은다 (hitLayers만)
        int count = Physics.OverlapSphereNonAlloc(center, radius, overlapBuffer, hitLayers);

        for (int i = 0; i < count; i++)
        {
            if (overlapBuffer[i].TryGetComponent(out Enemy enemy) == false || enemy.IsDead || hitEnemies.Contains(enemy))
                continue;

            bool isHit;
            if (isBlast)
                isHit = GetFlatOffset(center, enemy).magnitude <= radius + enemy.Radius;   // 원에 몸이 걸침
            else
                isHit = IsInFan(enemy, swingDirection);

            if (isHit)
                hitEnemies.Add(enemy);
        }
    }

    // 적 몸이 부채꼴(플레이어 자리, direction 방향, hitAngle °, 사거리 hitRange m)에 걸쳤는지.
    // 몸이 걸친 것까지 보므로 바닥에 그린 부채꼴보다 적 반경만큼 넓다 (붙은 적이 서로 밀려 옆으로 서도 맞게)
    private bool IsInFan(Enemy enemy, Vector3 direction)
    {
        Vector3 toEnemy = GetFlatOffset(transform.position, enemy);
        float distance = toEnemy.magnitude;
        if (distance > swingConfig.hitRange + enemy.Radius)
            return false;

        // 반각 + 몸이 차지하는 각도(asin(반경 / 거리)) 안이면 몸이 걸친 것
        float bodyAngle = Mathf.Asin(Mathf.Clamp01(enemy.Radius / Mathf.Max(distance, 0.01f))) * Mathf.Rad2Deg;
        return Vector3.Angle(direction, toEnemy) <= swingConfig.hitAngle * 0.5f + bodyAngle;
    }

    // from에서 적 중심까지 바닥 방향 거리 (높이 차이는 무시)
    private Vector3 GetFlatOffset(Vector3 from, Enemy enemy)
    {
        Vector3 offset = enemy.transform.position - from;
        offset.y = 0f;
        return offset;
    }

    // 판정이 끝났을 때 맞은 적에게 피해 · 면 효과를 주고 조합 판정을 한다.
    private void EndHit()
    {
        bool isHit = hitEnemies.Count > 0;

        // 1. 맞은 적에게 면 피해 · 면 효과 (적중했을 때만). 피버 중에는 해머 직접 피해가 커진다
        float damageMultiplier = 1f;
        if (cheerGauge.IsFever)
            damageMultiplier = cheerConfig.feverDamageMultiplier;

        if (isHit)
            faceEffectRunner.Run(swingFace, hitEnemies, swingDirection, damageMultiplier);

        // 2. 조합 판정 (적중했을 때만 조합이 터짐, 헛스윙은 기록만 넘김).
        //    램프 · 잭팟 잠금은 UI_Pair가 PairTracker를 보고 그린다
        bool isJackpot;
        int slot = playerDice.PairTracker.TryBreak(swingFace.pip, isHit, out isJackpot);

        // 3. 조합 효과 · 환호 (조합이 터졌을 때만, 면 효과 다음). 효과는 램프 칸에 고정이라 잭팟으로 짝이 바뀌어도 같다
        if (slot >= 0)
            BreakPair(slot, isJackpot, hitEnemies, swingDirection);

        // 4. 히트스톱: 잭팟 > 조합 > 일반 타격 중 가장 큰 것 하나만 (헛스윙은 없음)
        if (isJackpot)
            hitFeel.HitStop(HitFeelLevel.Jackpot);
        else if (slot >= 0)
            hitFeel.HitStop(HitFeelLevel.PairBreak);
        else if (isHit)
            hitFeel.HitStop(HitFeelLevel.Normal);
    }

    // slot 칸의 조합 효과를 내고 환호를 올린다. 효과는 램프 칸에 고정이라 잭팟으로 짝이 바뀌어도 같다
    private void BreakPair(int slot, bool isJackpot, List<Enemy> enemies, Vector3 direction)
    {
        pairEffectRunner.Run(playerDice.PairTracker.GetPair(slot).effect, enemies, direction, isJackpot);
        cheerGauge.AddPairBreak(isJackpot);
        OnPairBreak?.Invoke(isJackpot);
    }
}
