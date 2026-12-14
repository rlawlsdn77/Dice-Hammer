using UnityEngine;
using UnityEngine.UI;

// 적 기본 클래스. 대상을 쫓아가다가 공격 거리 안이면 멈춰서 공격한다 (예고 → 내려치기 → 간격).
// 적 종류는 이 클래스를 상속한다. CharacterController.Move로 움직여서 적끼리 겹치지 않는다.
public class Enemy : MonoBehaviour
{
    // 넉백으로 밀려나는 시간 (초). 이 시간 동안 같은 속도로 밀려난다
    private const float KnockbackTime = 0.25f;

    // 맞았을 때 몸이 하얗게 번쩍이는 시간 (초)
    private const float HitFlashTime = 0.1f;

    // 쓰러질 때 하얗게 번쩍이며 작아져 사라지는 시간 (초). 그동안 판정에 안 걸리고 길도 막지 않는다
    private const float DyingTime = 0.2f;

    [Header("몬스터 SO (적 종류마다 다름)")]
    [SerializeField] private EnemyConfig enemyConfig;

    [Header("맞았을 때 몸 색 (모델 기본색에 곱함, 1보다 크면 밝아짐)")]
    [SerializeField] private GameObject model;   // 색을 바꿀 캐릭터 모델 (자식 Model)
    [ColorUsage(false, true)][SerializeField] private Color hitFlashColor = new Color(3f, 3f, 3f);        // 맞은 직후
    [ColorUsage(false, true)][SerializeField] private Color knockbackColor = new Color(4f, 1.5f, 3f);     // 5 강타로 밀려나는 동안 (분홍. 옷이 짙은 초록이라 초록도 1보다 커야 어두워지지 않음)

    // 1 표식이 붙어 있는 동안 발밑에 켜는 흰 원 (자식 MarkRing, 평소 꺼짐)
    [SerializeField] private GameObject markRing;

    // 공격 예고 바닥 원 (자식 Telegraph, FloorFan 셰이더 360°). 예고하는 동안만 켠다. 원 안이 맞는 범위
    [SerializeField] private GameObject telegraph;

    // 예고 원 안에서 작은 원부터 커지는 진한 빨간 원 (Telegraph의 자식). 예고 원만큼 다 차면 내려친다
    [SerializeField] private Transform telegraphFill;

    [Header("머리 위 체력바")]
    [SerializeField] private Transform healthBar;       // 체력바 캔버스 (자식 HealthBar). 늘 화면을 똑바로 보게 돌린다
    [SerializeField] private Transform healthBarFill;   // 남은 체력만큼 가로로 줄어드는 빨간 막대 (왼쪽 끝 기준)
    [SerializeField] private Color markedBarColor = Color.white;   // 1 표식이 붙어 있는 동안의 막대 색

    private CharacterController characterController;
    private EnemyPool pool;               // 죽으면 돌아갈 풀. EnemyPool이 꺼낼 때 정해 준다
    private Transform target;             // 쫓아갈 대상 (보통 플레이어). EnemyPool이 꺼낼 때 정해 준다
    private PlayerHealth targetHealth;    // 내려칠 때 피해를 줄 대상
    private CheerGauge targetCheer;       // 쓰러질 때 환호를 올려 줄 게이지 (대상에 붙어 있음)
    private float targetRadius;           // 대상 몸 반경 (m). 몸이 예고 원에 걸치면 맞는다

    private float hp;
    private bool isTelegraphing;          // 공격 예고 중인지
    private float telegraphElapsedTime;   // 예고 시작 뒤 지난 시간
    private float attackElapsedTime;      // 마지막으로 내려친 뒤 지난 시간

    private Image healthBarImage;         // 체력 막대 그림 (표식이 붙으면 색을 바꿈)
    private Color normalBarColor;         // 체력 막대 원래 색
    private float markRemainTime;         // 0보다 크면 1 표식이 붙어 있음
    private float markDamageBonus;        // 표식이 붙어 있는 동안 받는 피해 증가 (0.2 = +20%)

    private Vector3 knockbackVelocity;    // 넉백으로 밀려나는 속도 (m/s)
    private float knockbackRemainTime;    // 0보다 크면 넉백 중 (움직이지도 공격하지도 않음)
    private float wallHitDamage;          // 넉백 중 레일에 부딪히면 받을 피해 (② 벽꽝만, 0이면 없음)
    private bool isWallHit;               // 이번 넉백 이동이 레일 같은 벽에 부딪혔는지 (OnControllerColliderHit)

    private Renderer[] modelRenderers;              // 모델의 몸 (모델 안의 꺼진 다른 캐릭터는 뺌)
    private MaterialPropertyBlock hitFlashBlock;    // 색을 넣은 블록. 재질 사본을 만들지 않으려고 씀
    private MaterialPropertyBlock knockbackBlock;
    private MaterialPropertyBlock shownBlock;       // 지금 모델에 넣어 둔 블록. null = 원래 색
    private float hitFlashRemainTime;               // 0보다 크면 하얗게 번쩍이는 중

    private Vector3 normalScale;          // 원래 크기 (쓰러질 때 줄였다가 꺼낼 때 되돌림)
    private float dyingElapsedTime;       // 쓰러지기 시작한 뒤 지난 시간

    // 몸 반경 (m). 스윙 판정이 몸이 부채꼴에 걸쳤는지 볼 때 쓴다
    public float Radius => characterController.radius;

    // 체력이 0이 되어 쓰러지는 중이거나 풀로 돌아갔으면 true (다시 꺼낼 때까지)
    public bool IsDead => hp <= 0f;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        normalScale = transform.localScale;
        healthBarImage = healthBarFill.GetComponent<Image>();
        normalBarColor = healthBarImage.color;

        // 예고 원을 앞 attackRange 지점에 반지름 attackRadius로 놓는다. 높이는 발 + 0.05m (십자 0.04m보다 위)
        float footY = characterController.center.y - characterController.height * 0.5f;
        float size = enemyConfig.attackRadius * 2f;
        telegraph.transform.localPosition = new Vector3(0f, footY + 0.05f, enemyConfig.attackRange);
        telegraph.transform.localScale = new Vector3(size, size, 1f);

        // 켜진 렌더러만 모음
        modelRenderers = model.GetComponentsInChildren<Renderer>();
        hitFlashBlock = new MaterialPropertyBlock();
        hitFlashBlock.SetColor("_BaseColor", hitFlashColor);
        knockbackBlock = new MaterialPropertyBlock();
        knockbackBlock.SetColor("_BaseColor", knockbackColor);
    }

    // 풀에서 꺼낼 때 위치 · 대상 · 체력을 정한다.
    // 켜기 전에 불러야 CharacterController가 위치를 되돌리지 않는다.
    public void Spawn(Vector3 position, Transform newTarget, EnemyPool ownerPool)
    {
        transform.position = position;
        target = newTarget;
        targetHealth = newTarget.GetComponent<PlayerHealth>();
        targetCheer = newTarget.GetComponent<CheerGauge>();
        targetRadius = newTarget.GetComponent<CharacterController>().radius;
        pool = ownerPool;

        hp = enemyConfig.maxHp;
        healthBarFill.localScale = Vector3.one;   // 체력바 가득
        isTelegraphing = false;
        telegraph.SetActive(false);
        markRemainTime = 0f;
        healthBarImage.color = normalBarColor;
        markRing.SetActive(false);
        knockbackRemainTime = 0f;
        wallHitDamage = 0f;
        hitFlashRemainTime = 0f;

        // 쓰러질 때 줄인 크기 · 끈 몸 · 체력바를 되돌린다
        transform.localScale = normalScale;
        characterController.enabled = true;
        healthBar.gameObject.SetActive(true);

        // 처음 붙었을 때는 바로 예고할 수 있게 간격이 다 지난 것으로 시작
        attackElapsedTime = enemyConfig.attackInterval;
    }

    // 해머 등에 맞았을 때. 체력이 0이 되면 쓰러지기 시작한다 (DyingTime 뒤에 풀로 돌아감)
    // 표식이 붙어 있으면 모든 피해(번개 연쇄 등 파생 피해 포함)가 커진다
    public void TakeDamage(float damage)
    {
        if (IsDead)
            return;

        if (markRemainTime > 0f)
            damage = damage * (1f + markDamageBonus);

        hp = hp - damage;
        if (hp <= 0f)
        {
            StartDying();
            return;
        }

        hitFlashRemainTime = HitFlashTime;

        // 남은 체력 비율만큼 막대를 줄인다 (1 = 가득, 0.5 = 절반)
        healthBarFill.localScale = new Vector3(hp / enemyConfig.maxHp, 1f, 1f);
    }

    // 1 표식: duration초 동안 받는 피해가 damageBonus만큼 커진다. 다시 걸면 시간만 새로 시작
    public void Mark(float duration, float damageBonus)
    {
        if (IsDead)
            return;

        markRemainTime = duration;
        markDamageBonus = damageBonus;
        healthBarImage.color = markedBarColor;
        markRing.SetActive(true);
    }

    // 5 강타 · ② 벽꽝: direction 쪽으로 distance m 밀려난다 (레일 · 다른 적에 막힘). 하던 공격 예고는 취소된다.
    // wallDamage가 0보다 크면(벽꽝) 밀려나다 레일에 부딪힐 때 그 피해를 한 번 받고 멈춘다
    public void Knockback(Vector3 direction, float distance, float wallDamage)
    {
        if (IsDead)
            return;

        direction.y = 0f;
        knockbackVelocity = direction.normalized * (distance / KnockbackTime);
        knockbackRemainTime = KnockbackTime;
        wallHitDamage = wallDamage;

        isTelegraphing = false;
        telegraph.SetActive(false);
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

        // 1. 표식 시간이 다 되면 체력 막대 색을 되돌리고 발밑 원을 끈다
        if (markRemainTime > 0f)
        {
            markRemainTime -= Time.deltaTime;
            if (markRemainTime <= 0f)
            {
                healthBarImage.color = normalBarColor;
                markRing.SetActive(false);
            }
        }

        // 2. 몸 색: 밀려나는 중 = 분홍, 맞은 직후 = 하얗게 번쩍, 나머지 = 원래 색. 바뀔 때만 렌더러에 넣는다
        if (hitFlashRemainTime > 0f)
            hitFlashRemainTime -= Time.deltaTime;

        MaterialPropertyBlock block = null;
        if (knockbackRemainTime > 0f)
            block = knockbackBlock;
        else if (hitFlashRemainTime > 0f)
            block = hitFlashBlock;

        if (block != shownBlock)
        {
            shownBlock = block;
            foreach (Renderer modelRenderer in modelRenderers)
                modelRenderer.SetPropertyBlock(block);
        }

        // 대상(플레이어)이 쓰러졌으면 그 자리에 선다. 하던 공격 예고도 끈다
        if (targetHealth.IsDead)
        {
            isTelegraphing = false;
            telegraph.SetActive(false);
            return;
        }

        // 3. 넉백 중이면 밀려나기만 한다. 마지막 프레임은 남은 시간만큼만 움직여서 정확히 distance m
        if (knockbackRemainTime > 0f)
        {
            float moveTime = Mathf.Min(Time.deltaTime, knockbackRemainTime);
            isWallHit = false;
            characterController.Move(knockbackVelocity * moveTime);
            knockbackRemainTime -= Time.deltaTime;

            // ② 벽꽝: 레일에 부딪히면 피해를 한 번 받고 멈춘다
            if (isWallHit && wallHitDamage > 0f)
            {
                float damage = wallHitDamage;
                wallHitDamage = 0f;
                knockbackRemainTime = 0f;
                TakeDamage(damage);
            }
            return;
        }

        // 4. 예고 중이면 멈춰서 기다렸다가, 예고가 끝나면 내려친다
        if (isTelegraphing)
        {
            telegraphElapsedTime += Time.deltaTime;

            // 안쪽 빨간 원을 키운다 (0 = 방금 예고 시작, 1 = 예고 원만큼 다 참 = 내려칠 때)
            float fillSize = telegraphElapsedTime / enemyConfig.attackTelegraphTime;
            telegraphFill.localScale = new Vector3(fillSize, fillSize, 1f);

            if (telegraphElapsedTime >= enemyConfig.attackTelegraphTime)
            {
                isTelegraphing = false;
                telegraph.SetActive(false);
                attackElapsedTime = 0f;
                Strike();
            }
            return;
        }

        attackElapsedTime += Time.deltaTime;

        // 대상 쪽 방향 (높이 차이는 무시)
        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;

        // 5. 공격 거리 안이면 멈춤 (적마다 다름: 경비원 1.2m, 방패병 · 경호원 1.5m).
        //    간격이 지났으면 대상 쪽으로 돌아서 예고를 시작한다 (예고 중에는 방향을 바꾸지 않음)
        if (toTarget.magnitude <= enemyConfig.attackRange)
        {
            if (attackElapsedTime >= enemyConfig.attackInterval)
            {
                transform.rotation = Quaternion.LookRotation(toTarget);
                isTelegraphing = true;
                telegraphElapsedTime = 0f;
                telegraphFill.localScale = new Vector3(0f, 0f, 1f);   // 안쪽 원은 크기 0부터
                telegraph.SetActive(true);
            }
            return;
        }

        // 6. 대상 쪽으로 이동. 길이 1짜리 방향 × 속도 × 시간 = 이번 프레임에 움직일 거리
        Vector3 moveDir = toTarget.normalized;
        characterController.Move(moveDir * enemyConfig.speed * Time.deltaTime);
        transform.rotation = Quaternion.LookRotation(moveDir);
    }

    // CharacterController.Move 중에 무언가에 부딪히면 불린다.
    // 다른 캐릭터(적 · 플레이어)가 아니고 옆에서 막는 면(바닥처럼 위를 보는 면은 뺌)이면 레일 같은 벽에 부딪힌 것
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        bool isCharacter = hit.collider is CharacterController;
        bool isSideFace = Mathf.Abs(hit.normal.y) < 0.5f;
        if (isCharacter == false && isSideFace)
            isWallHit = true;
    }

    // 적이 돌아도 체력바는 늘 화면을 똑바로 보게, 몸을 돌린 뒤(Update 뒤)에 카메라와 같은 방향으로 맞춘다
    private void LateUpdate()
    {
        healthBar.rotation = Camera.main.transform.rotation;
    }

    // 쓰러지기 시작: 환호를 올리고, 몸을 하얗게 하고, 판정 · 길 막기에서 빠지고(캐릭터 컨트롤러 끔), 체력바 · 예고 · 표식을 끈다
    private void StartDying()
    {
        targetCheer.AddKill();
        dyingElapsedTime = 0f;
        characterController.enabled = false;

        isTelegraphing = false;
        telegraph.SetActive(false);
        markRing.SetActive(false);
        healthBar.gameObject.SetActive(false);

        shownBlock = hitFlashBlock;
        foreach (Renderer modelRenderer in modelRenderers)
            modelRenderer.SetPropertyBlock(hitFlashBlock);
    }

    // 쓰러지는 중: DyingTime 동안 크기를 1 → 0으로 줄이고, 다 줄면 풀로 돌아간다
    private void UpdateDying()
    {
        dyingElapsedTime += Time.deltaTime;
        float size = 1f - dyingElapsedTime / DyingTime;
        if (size <= 0f)
        {
            pool.Return(this);
            return;
        }
        transform.localScale = normalScale * size;
    }

    // 내려치기: 대상 몸이 예고 원에 걸쳐 있으면 피해를 준다 (예고 동안 피했으면 안 맞음)
    private void Strike()
    {
        Vector3 toTarget = target.position - telegraph.transform.position;
        toTarget.y = 0f;

        if (toTarget.magnitude <= enemyConfig.attackRadius + targetRadius)
            targetHealth.TakeDamage(enemyConfig.attack);
    }
}
