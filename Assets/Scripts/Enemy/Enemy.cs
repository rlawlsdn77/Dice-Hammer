using UnityEngine;
using UnityEngine.UI;

// 적 기본 클래스 = 칩 경비원. 대상을 쫓아가다가 공격 거리 안이면 멈춰서 공격한다 (원 예고 → 내려치기 → 간격).
// 모든 적이 같이 쓰는 것(체력 · 체력바 · 표식 · 넉백 · 기절 · 몸 색 · 쓰러짐)은 여기서 하고,
// 종류마다 다른 것은 protected virtual을 덮어써서 바꾼다: 행동(UpdateBehavior) · 공격(Strike) · 받는 피해(AdjustDamage) · 넉백을 받는지(CanBeKnockedBack).
// CharacterController.Move로 움직여서 적끼리 겹치지 않는다.
// 수치는 EnemyConfig, 색 · 시간은 FeedbackConfig. 연결(렌더러)과 예고 표시 크기는 편집 중에 프리팹에 미리 넣어 둔다 (Bake).
public class Enemy : MonoBehaviour, IBakeable
{
    [Header("수치 (적 종류마다 다름) · 표시")]
    [SerializeField] protected EnemyConfig enemyConfig;
    [SerializeField] protected FeedbackConfig feedbackConfig;

    [Header("자식 연결")]
    [SerializeField] protected GameObject model;          // 색을 바꿀 캐릭터 모델 (자식 Model)
    [SerializeField] private GameObject markRing;         // 1 표식이 붙어 있는 동안 발밑에 켜는 흰 원 (자식 MarkRing, 평소 꺼짐)
    [SerializeField] protected GameObject telegraph;      // 공격 예고 바닥 표시 (자식 Telegraph). 안이 맞는 범위
    [SerializeField] protected Transform telegraphFill;   // 예고 안에서 0부터 커지는 진한 부분. 다 차면 공격한다
    [SerializeField] private Transform healthBar;         // 머리 위 체력바 캔버스. 늘 화면을 똑바로 보게 돌린다
    [SerializeField] private Transform healthBarFill;     // 남은 체력만큼 가로로 줄어드는 막대 (왼쪽 끝 기준)

    [Header("편집 중에 채움 (Bake)")]
    [SerializeField] private Image healthBarImage;        // 체력 막대 그림 (표식이 붙으면 색을 바꿈)
    [SerializeField] private Renderer[] modelRenderers;   // 모델의 켜진 렌더러 (모델 안의 꺼진 다른 캐릭터는 뺌)

    protected CharacterController characterController;
    private EnemyPool pool;                   // 죽으면 돌아갈 풀
    protected Transform target;               // 쫓아갈 대상 (플레이어)
    protected PlayerHealth targetHealth;      // 공격할 때 피해를 줄 대상
    protected PlayerController targetController;   // 밀쳐 낼 대상 (방패병)
    private CheerGauge targetCheer;           // 쓰러질 때 환호를 올려 줄 게이지
    private UI_DamageNumbers damageNumbers;   // 머리 위 피해 숫자
    protected float targetRadius;             // 대상 몸 반경 (m). 몸이 예고에 걸치면 맞는다

    private float hp;
    protected bool isTelegraphing;            // 공격 예고 중인지
    protected float telegraphElapsedTime;     // 예고 시작 뒤 지난 시간
    protected float attackElapsedTime;        // 마지막으로 공격한 뒤 지난 시간

    private Color normalBarColor;             // 체력 막대 원래 색
    private float markRemainTime;             // 0보다 크면 1 표식이 붙어 있음
    private float markDamageBonus;            // 표식이 붙어 있는 동안 받는 피해 증가 (0.2 = +20%)

    private Vector3 knockbackVelocity;        // 넉백으로 밀려나는 속도 (m/s)
    private float knockbackRemainTime;        // 0보다 크면 넉백 중 (움직이지도 공격하지도 않음)
    private float wallHitDamage;              // 넉백 중 레일에 부딪히면 받을 피해 (② 벽꽝만, 0이면 없음)
    private float enemyHitDamage;             // 넉백 중 다른 적과 부딪히면 두 적이 받을 피해 (각인 당구, 0이면 없음)
    protected bool isWallHit;                 // 이번 이동이 레일 같은 벽에 부딪혔는지 (OnControllerColliderHit)
    private Enemy hitEnemy;                   // 이번 이동에 부딪힌 다른 적 (OnControllerColliderHit)

    private float stunRemainTime;             // 0보다 크면 기절 중 (움직이지도 공격하지도 않음)
    private float stunDamageBonus;            // 기절 동안 받는 피해 증가 (0.5 = +50%)

    private MaterialPropertyBlock hitFlashBlock;    // 색을 넣은 블록. 재질 사본을 만들지 않으려고 씀 (블록은 저장이 안 돼서 Bind에서 만듦)
    private MaterialPropertyBlock knockbackBlock;
    private MaterialPropertyBlock stunBlock;        // 기절 중 색
    private MaterialPropertyBlock telegraphBlock;   // 공격 예고 중 깜빡이는 빨강
    private MaterialPropertyBlock shownBlock;       // 지금 모델에 넣어 둔 블록. null = 원래 색
    private float hitFlashRemainTime;               // 0보다 크면 하얗게 번쩍이는 중

    private Vector3 normalScale;              // 원래 크기 (쓰러질 때 줄였다가 꺼낼 때 되돌림)
    private float dyingElapsedTime;           // 쓰러지기 시작한 뒤 지난 시간

    public EnemyType Type => enemyConfig.type;
    public EnemyConfig Config => enemyConfig;

    // 몸 반경 (m). 스윙 판정이 몸이 부채꼴에 걸쳤는지 볼 때 쓴다
    public float Radius => characterController.radius;

    // 체력이 0이 되어 쓰러지는 중이거나 풀로 돌아갔으면 true (다시 꺼낼 때까지)
    public bool IsDead => hp <= 0f;

    public bool IsStunned => stunRemainTime > 0f;

    // 지금 남은 체력 (경호원 일격처럼 남은 체력만큼 피해를 줄 때)
    protected float Hp => hp;

    // 넉백을 받는지. 방패병은 가드 중에 안 받는다
    protected virtual bool CanBeKnockedBack => true;

    // 편집 중: 연결을 채우고 예고 표시를 놓는다
    public void Bake()
    {
#if UNITY_EDITOR
        Image barImage = healthBarFill.GetComponent<Image>();
        if (healthBarImage != barImage)
        {
            BakeUtility.Record(this);
            healthBarImage = barImage;
            BakeUtility.Done(this);
        }

        Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
        if (modelRenderers == null || System.Linq.Enumerable.SequenceEqual(modelRenderers, renderers) == false)
        {
            BakeUtility.Record(this);
            modelRenderers = renderers;
            BakeUtility.Done(this);
        }

        CharacterController body = GetComponent<CharacterController>();
        BakeTelegraph(body.center.y - body.height * 0.5f + feedbackConfig.telegraphHeight);
#endif
    }

#if UNITY_EDITOR
    // 편집 중: 예고 표시를 놓는다. 기본은 앞 attackRange 지점에 반지름 attackRadius 원 (height = 발 + telegraphHeight)
    protected virtual void BakeTelegraph(float height)
    {
        float size = enemyConfig.attackRadius * 2f;
        BakeUtility.SetLocalPosition(telegraph.transform, new Vector3(0f, height, enemyConfig.attackRange));
        BakeUtility.SetLocalScale(telegraph.transform, new Vector3(size, size, 1f));
    }
#endif

    // 풀이 판 시작에 한 번 부른다 (미리 만들어 꺼 둔 적이라 Awake가 아직 안 불렸을 때). 대상 · 풀 · 피해 숫자 · 색 블록을 정한다
    public virtual void Bind(EnemyPool ownerPool, Transform newTarget, UI_DamageNumbers newDamageNumbers)
    {
        damageNumbers = newDamageNumbers;
        characterController = GetComponent<CharacterController>();
        pool = ownerPool;
        target = newTarget;
        targetHealth = newTarget.GetComponent<PlayerHealth>();
        targetController = newTarget.GetComponent<PlayerController>();
        targetCheer = newTarget.GetComponent<CheerGauge>();
        targetRadius = newTarget.GetComponent<CharacterController>().radius;

        normalScale = transform.localScale;
        normalBarColor = healthBarImage.color;

        hitFlashBlock = MakeColorBlock(feedbackConfig.hitFlashColor);
        knockbackBlock = MakeColorBlock(feedbackConfig.knockbackColor);
        stunBlock = MakeColorBlock(feedbackConfig.stunColor);
        telegraphBlock = MakeColorBlock(feedbackConfig.telegraphBlinkColor);
    }

    // 풀에서 꺼낼 때 위치 · 체력 · 상태를 처음으로 되돌린다.
    // 켜기 전에 불러야 CharacterController가 위치를 되돌리지 않는다.
    public void Spawn(Vector3 position)
    {
        transform.position = position;

        hp = enemyConfig.maxHp;
        healthBarFill.localScale = Vector3.one;   // 체력바 가득
        isTelegraphing = false;
        telegraph.SetActive(false);
        markRemainTime = 0f;
        healthBarImage.color = normalBarColor;
        markRing.SetActive(false);
        knockbackRemainTime = 0f;
        wallHitDamage = 0f;
        enemyHitDamage = 0f;
        stunRemainTime = 0f;
        hitFlashRemainTime = 0f;

        // 쓰러질 때 줄인 크기 · 끈 몸 · 체력바 · 하얀 몸을 되돌린다
        transform.localScale = normalScale;
        characterController.enabled = true;
        healthBar.gameObject.SetActive(true);
        SetBodyBlock(null);

        // 처음 붙었을 때는 바로 예고할 수 있게 간격이 다 지난 것으로 시작
        attackElapsedTime = enemyConfig.attackInterval;

        OnSpawned();
    }

    // 꺼낼 때 종류만의 상태를 처음으로 (가드 · 머리 숫자 등)
    protected virtual void OnSpawned()
    {
    }

    // 맞았을 때. 체력이 0이 되면 쓰러지기 시작한다 (dyingTime 뒤에 풀로 돌아감).
    // 종류마다 받는 피해를 먼저 바꾸고(AdjustDamage), 표식 · 기절이면 모든 피해(파생 피해 포함)가 커진다
    public void TakeDamage(HitInfo hit)
    {
        if (IsDead)
            return;

        float damage = AdjustDamage(hit);

        bool isMarked = markRemainTime > 0f;
        if (isMarked)
            damage = damage * (1f + markDamageBonus);
        if (IsStunned)
            damage = damage * (1f + stunDamageBonus);

        damageNumbers.Show(transform.position, damage, hit.IsDerived, isMarked);

        hp = hp - damage;
        if (hp <= 0f)
        {
            StartDying();
            return;
        }

        hitFlashRemainTime = feedbackConfig.hitFlashTime;

        // 남은 체력 비율만큼 막대를 줄인다 (1 = 가득, 0.5 = 절반)
        healthBarFill.localScale = new Vector3(hp / enemyConfig.maxHp, 1f, 1f);
    }

    // 종류마다 받는 피해를 바꾼다 (방패병 가드 · 경호원 일격). 기본은 그대로
    protected virtual float AdjustDamage(HitInfo hit)
    {
        return hit.damage;
    }

    // 1 표식: duration초 동안 받는 피해가 damageBonus만큼 커진다. 다시 걸면 시간만 새로 시작
    public void Mark(float duration, float damageBonus)
    {
        if (IsDead)
            return;

        markRemainTime = duration;
        markDamageBonus = damageBonus;
        healthBarImage.color = feedbackConfig.markedBarColor;
        markRing.SetActive(true);
    }

    // 5 강타 · ② 벽꽝: direction 쪽으로 distance m 밀려난다 (레일 · 다른 적에 막힘). 하던 공격은 취소된다.
    // wallDamage가 0보다 크면(벽꽝) 밀려나다 레일에 부딪힐 때 그 피해를 한 번 받고 멈춘다.
    // otherEnemyDamage가 0보다 크면(각인 당구) 다른 적과 부딪혀도 두 적 모두 그 피해를 받고 멈춘다
    public void Knockback(Vector3 direction, float distance, float wallDamage, float otherEnemyDamage)
    {
        if (IsDead || CanBeKnockedBack == false)
            return;

        direction.y = 0f;
        knockbackVelocity = direction.normalized * (distance / enemyConfig.knockbackTime);
        knockbackRemainTime = enemyConfig.knockbackTime;
        wallHitDamage = wallDamage;
        enemyHitDamage = otherEnemyDamage;

        CancelAttack();
    }

    // 기절: duration초 동안 움직이지도 공격하지도 않고, 받는 피해가 damageBonus만큼 커진다. 하던 공격은 취소된다
    public void Stun(float duration, float damageBonus)
    {
        if (IsDead)
            return;

        stunRemainTime = duration;
        stunDamageBonus = damageBonus;
        CancelAttack();
    }

    // 하던 공격(예고)을 멈춘다. 돌진처럼 공격 중 상태가 더 있는 종류는 OnAttackCancelled에서 같이 끈다
    protected void CancelAttack()
    {
        isTelegraphing = false;
        telegraph.SetActive(false);
        OnAttackCancelled();
    }

    protected virtual void OnAttackCancelled()
    {
    }

    private void Update()
    {
        if (target == null)
            return;

        // 0. 쓰러지는 중이면 작아지기만 하고, 다 작아지면 풀로 돌아간다
        if (IsDead)
        {
            UpdateDying();
            return;
        }

        // 1. 표식 · 기절 시간
        if (markRemainTime > 0f)
        {
            markRemainTime -= Time.deltaTime;
            if (markRemainTime <= 0f)
            {
                healthBarImage.color = normalBarColor;
                markRing.SetActive(false);
            }
        }
        if (stunRemainTime > 0f)
            stunRemainTime -= Time.deltaTime;

        // 2. 몸 색
        UpdateBodyColor();

        // 대상(플레이어)이 쓰러졌으면 그 자리에 선다. 하던 공격도 끈다
        if (targetHealth.IsDead)
        {
            if (isTelegraphing)
                CancelAttack();
            return;
        }

        // 3. 넉백 중이면 밀려나기만 한다
        if (knockbackRemainTime > 0f)
        {
            UpdateKnockback();
            return;
        }

        // 4. 기절 중이면 아무것도 안 한다
        if (IsStunned)
            return;

        // 5. 종류마다 행동 (기본 = 쫓아가서 원 예고 → 내려치기)
        UpdateBehavior();
    }

    // 넉백 이동. 마지막 프레임은 남은 시간만큼만 움직여서 정확히 distance m
    private void UpdateKnockback()
    {
        float moveTime = Mathf.Min(Time.deltaTime, knockbackRemainTime);
        isWallHit = false;
        hitEnemy = null;
        characterController.Move(knockbackVelocity * moveTime);
        knockbackRemainTime -= Time.deltaTime;

        // ② 벽꽝: 레일에 부딪히면 피해를 한 번 받고 멈춘다
        if (isWallHit && wallHitDamage > 0f)
        {
            float damage = wallHitDamage;
            wallHitDamage = 0f;
            knockbackRemainTime = 0f;
            TakeDamage(HitInfo.Derived(damage));
        }

        // 각인 당구: 다른 적과 부딪히면 두 적 모두 피해를 한 번 받고 멈춘다
        if (hitEnemy != null && enemyHitDamage > 0f && IsDead == false && hitEnemy.IsDead == false)
        {
            float damage = enemyHitDamage;
            Enemy other = hitEnemy;
            enemyHitDamage = 0f;
            wallHitDamage = 0f;
            knockbackRemainTime = 0f;
            TakeDamage(HitInfo.Derived(damage));
            other.TakeDamage(HitInfo.Derived(damage));
        }
    }

    // 칩 경비원 행동: 예고 중이면 멈춰서 기다렸다가 공격, 공격 거리 안이면 간격마다 예고 시작, 아니면 대상 쪽으로 이동
    protected virtual void UpdateBehavior()
    {
        attackElapsedTime += Time.deltaTime;

        if (isTelegraphing)
        {
            UpdateTelegraph();
            return;
        }

        Vector3 toTarget = GetFlatToTarget();

        // 공격 거리 안이면 멈춤. 간격이 지났으면 대상 쪽으로 돌아서 예고를 시작한다 (예고 중에는 방향을 바꾸지 않음)
        if (toTarget.magnitude <= enemyConfig.attackRange)
        {
            if (attackElapsedTime >= enemyConfig.attackInterval)
            {
                transform.rotation = Quaternion.LookRotation(toTarget);
                StartTelegraph();
            }
            return;
        }

        MoveTowards(toTarget, enemyConfig.speed);
    }

    // 예고 시작: 예고 표시를 켜고 진한 부분을 0부터
    protected void StartTelegraph()
    {
        isTelegraphing = true;
        telegraphElapsedTime = 0f;
        telegraphFill.localScale = new Vector3(0f, 0f, 1f);
        telegraph.SetActive(true);
    }

    // 예고 진행: 진한 부분을 키우고(0 = 방금 시작, 1 = 다 참), 예고 시간이 지나면 공격한다
    protected void UpdateTelegraph()
    {
        telegraphElapsedTime += Time.deltaTime;
        float fillSize = Mathf.Min(1f, telegraphElapsedTime / enemyConfig.attackTelegraphTime);
        telegraphFill.localScale = new Vector3(fillSize, fillSize, 1f);

        if (telegraphElapsedTime >= enemyConfig.attackTelegraphTime)
        {
            isTelegraphing = false;
            telegraph.SetActive(false);
            attackElapsedTime = 0f;
            Strike();
        }
    }

    // 공격: 대상 몸이 예고 원에 걸쳐 있으면 피해를 준다 (예고 동안 피했으면 안 맞음)
    protected virtual void Strike()
    {
        Vector3 toTarget = target.position - telegraph.transform.position;
        toTarget.y = 0f;

        if (toTarget.magnitude <= enemyConfig.attackRadius + targetRadius)
            OnStrikeHit(targetHealth.TakeDamage(enemyConfig.attack));
    }

    // 공격이 대상에 닿았을 때 (맞았는지 · 막혔는지 · 무적이었는지는 result). 방패병은 밀쳐 낸다
    protected virtual void OnStrikeHit(HurtResult result)
    {
    }

    // 대상 쪽 방향 (높이 차이는 무시)
    protected Vector3 GetFlatToTarget()
    {
        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;
        return toTarget;
    }

    // direction 쪽으로 speed m/s로 이동하고 그쪽을 바라본다
    protected void MoveTowards(Vector3 direction, float speed)
    {
        Vector3 moveDir = direction.normalized;
        characterController.Move(moveDir * speed * Time.deltaTime);
        transform.rotation = Quaternion.LookRotation(moveDir);
    }

    // direction 쪽으로 몸을 돌린다. turnSpeed가 0이면 바로, 아니면 초당 turnSpeed°씩
    protected void TurnTowards(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.0001f)
            return;

        Quaternion look = Quaternion.LookRotation(direction);
        if (enemyConfig.turnSpeed <= 0f)
            transform.rotation = look;
        else
            transform.rotation = Quaternion.RotateTowards(transform.rotation, look, enemyConfig.turnSpeed * Time.deltaTime);
    }

    // CharacterController.Move 중에 무언가에 부딪히면 불린다.
    // 다른 캐릭터(적 · 플레이어)가 아니고 옆에서 막는 면(바닥처럼 위를 보는 면은 뺌)이면 레일 같은 벽에 부딪힌 것
    // 다른 적이면 그 적을 기억해 둔다 (각인 당구)
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        bool isCharacter = hit.collider is CharacterController;
        if (isCharacter && hit.collider.TryGetComponent(out Enemy other) && other != this)
            hitEnemy = other;
        bool isSideFace = Mathf.Abs(hit.normal.y) < 0.5f;
        if (isCharacter == false && isSideFace)
            isWallHit = true;
    }

    // 적이 돌아도 체력바는 늘 화면을 똑바로 보게, 몸을 돌린 뒤(Update 뒤)에 카메라와 같은 방향으로 맞춘다
    protected virtual void LateUpdate()
    {
        healthBar.rotation = Camera.main.transform.rotation;
    }

    // 몸 색: 밀려나는 중 = 분홍, 맞은 직후 = 하얗게 번쩍, 기절 중 = 기절 색, 공격 예고 중 = 빨강 깜빡임, 나머지 = 원래 색
    private void UpdateBodyColor()
    {
        if (hitFlashRemainTime > 0f)
            hitFlashRemainTime -= Time.deltaTime;

        MaterialPropertyBlock block = null;
        if (knockbackRemainTime > 0f)
            block = knockbackBlock;
        else if (hitFlashRemainTime > 0f)
            block = hitFlashBlock;
        else if (IsStunned)
            block = stunBlock;
        else if (isTelegraphing && IsTelegraphBlinkOn())
            block = telegraphBlock;
        SetBodyBlock(block);
    }

    // 예고 시작부터 telegraphBlinkInterval마다 켜짐 · 꺼짐 (켜짐부터)
    private bool IsTelegraphBlinkOn()
    {
        int blinkIndex = (int)(telegraphElapsedTime / feedbackConfig.telegraphBlinkInterval);
        return blinkIndex % 2 == 0;
    }

    private static MaterialPropertyBlock MakeColorBlock(Color color)
    {
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        block.SetColor("_BaseColor", color);
        return block;
    }

    // 모델 색 블록을 바꾼다 (바뀔 때만 렌더러에 넣음). null = 원래 색
    private void SetBodyBlock(MaterialPropertyBlock block)
    {
        if (block == shownBlock)
            return;

        shownBlock = block;
        foreach (Renderer modelRenderer in modelRenderers)
            modelRenderer.SetPropertyBlock(block);
    }

    // 쓰러지기 시작: 처치를 알리고, 몸을 하얗게 하고, 판정 · 길 막기에서 빠지고(캐릭터 컨트롤러 끔), 체력바 · 예고 · 표식을 끈다
    private void StartDying()
    {
        targetCheer.AddKill();
        pool.NotifyKilled(this);
        dyingElapsedTime = 0f;
        characterController.enabled = false;

        CancelAttack();
        markRing.SetActive(false);
        healthBar.gameObject.SetActive(false);
        SetBodyBlock(hitFlashBlock);
    }

    // 쓰러지는 중: dyingTime 동안 크기를 1 → 0으로 줄이고, 다 줄면 풀로 돌아간다
    private void UpdateDying()
    {
        dyingElapsedTime += Time.deltaTime;
        float size = 1f - dyingElapsedTime / enemyConfig.dyingTime;
        if (size <= 0f)
        {
            pool.Return(this);
            return;
        }
        transform.localScale = normalScale * size;
    }
}
