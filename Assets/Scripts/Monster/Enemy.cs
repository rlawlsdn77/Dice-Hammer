using UnityEngine;

// 적 기본 클래스. 대상을 쫓아가다가 공격 거리 안이면 멈춘다.
// 적 종류는 이 클래스를 상속한다. CharacterController.Move로 움직여서 적끼리 겹치지 않는다.
public class Enemy : MonoBehaviour
{
    [Header("몬스터 SO (적 종류마다 다름)")]
    [SerializeField] private EnemyConfig enemyConfig;

    private CharacterController characterController;
    private Transform target;   // 쫓아갈 대상 (보통 플레이어). EnemyPool이 꺼낼 때 정해 준다

    // 몸 반경 (m). 스윙 판정이 몸이 부채꼴에 걸쳤는지 볼 때 쓴다
    public float Radius => characterController.radius;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    // 풀에서 꺼낼 때 위치 · 대상을 정한다.
    // 켜기 전에 불러야 CharacterController가 위치를 되돌리지 않는다.
    public void Spawn(Vector3 position, Transform newTarget)
    {
        transform.position = position;
        target = newTarget;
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
}
