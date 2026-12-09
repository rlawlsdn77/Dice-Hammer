using UnityEngine;

// 적 기본 클래스. 적 4종(칩 경비원 · 카드 방패병 · 룰렛 굴리개 · 주사위 머리 경호원)이 상속한다 (기획서 3-7, 5).
// 지금은 플레이어를 쫓아가서 가까우면 멈추는 것만 있음. 체력 · 공격 · 피격은 칩 경비원 작업 때 추가.
// 이동은 CharacterController (작업현황 5-1 결정): 물리 시뮬레이션 없이 Move로 직접 움직이므로 가볍고,
// 적끼리는 서로의 콜라이더에 막혀서 겹치지 않는다. 넉백 · 벽꽝도 나중에 같은 Move로 처리한다.
public class Enemy : MonoBehaviour
{
    [Header("몬스터 SO (적 종류마다 다름)")]
    [SerializeField] private EnemyConfig enemyConfig;

    private CharacterController characterController;
    private Transform target;   // 쫓아갈 대상 (보통 플레이어). EnemyPool이 꺼낼 때 정해 준다

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    // EnemyPool이 꺼낼 때(아직 꺼져 있을 때) 호출. 위치 · 대상을 정하고 이전 상태를 지운다.
    // 꺼져 있을 때 옮겨야 CharacterController가 위치를 되돌리지 않는다.
    public void Spawn(Vector3 position, Transform newTarget)
    {
        transform.position = position;
        target = newTarget;
        // 체력 같은 값은 나중에 여기서 처음 값으로 되돌린다
    }

    private void Update()
    {
        if (target == null)
            return;

        // 대상 쪽 방향 (높이 차이는 무시)
        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;

        // 공격 거리 안이면 멈춤 (적마다 다름: 경비원 1.2m, 방패병 · 경호원 1.5m)
        if (toTarget.magnitude <= enemyConfig.attackRange)
            return;

        // 길이 1짜리 방향 × 속도 × 시간 = 이번 프레임에 움직일 거리
        Vector3 moveDir = toTarget.normalized;
        characterController.Move(moveDir * enemyConfig.speed * Time.deltaTime);
        transform.rotation = Quaternion.LookRotation(moveDir);
    }

    // (나중에) 적이 아주 많아지면 격자(공간 해시)로 가까운 적만 찾아서 서로 밀어내기.
}
