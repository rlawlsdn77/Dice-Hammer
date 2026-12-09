using UnityEngine;
using UnityEngine.Serialization;

// 적 기본 클래스. 적 4종(칩 경비원 · 카드 방패병 · 룰렛 굴리개 · 주사위 머리 경호원)이 상속한다 (기획서 3-7, 5).
// 지금은 플레이어를 쫓아가서 가까우면 멈추는 것만 있음. 체력 · 공격 · 피격은 칩 경비원 작업 때 추가.
public class Enemy : MonoBehaviour
{
    [Header("몬스터 SO")]
    [SerializeField] private EnemyConfig enemyConfig;

    // FormerlySerializedAs: 변수 이름을 Player → player로 바꿔도 씬에 연결해 둔 값이 유지되게 한다
    [Header("목표 대상 (보통 플레이어임)")]
    [FormerlySerializedAs("Player")]
    [SerializeField] private GameObject player;

    [Header("이 거리 안이면 멈춤")]
    [SerializeField] private float stopDistance = 1.2f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // 충돌로 넘어지거나 빙글빙글 돌지 않게
    }

    // Rigidbody가 있으면 transform을 직접 움직이지 말고 FixedUpdate에서 Rigidbody로 움직인다.
    private void FixedUpdate()
    {
        // 플레이어 쪽 방향 (높이 차이는 무시)
        Vector3 toPlayer = player.transform.position - rb.position;
        toPlayer.y = 0f;

        // 붙으면 멈춤 (계속 밀어붙이면 다시 튕겨나감)
        if (toPlayer.magnitude <= stopDistance)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            return;
        }

        // 길이 1짜리 방향 × 속도. 매 물리 프레임 속도를 직접 정해서 충돌 반발이 쌓이지 않게 한다. y는 중력에 맡긴다.
        Vector3 moveDir = toPlayer.normalized;
        rb.linearVelocity = new Vector3(moveDir.x * enemyConfig.speed, rb.linearVelocity.y, moveDir.z * enemyConfig.speed);
        rb.MoveRotation(Quaternion.LookRotation(moveDir));
    }
}
