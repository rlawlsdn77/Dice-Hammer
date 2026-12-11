using UnityEngine;

// 공격 범위 부채꼴을 플레이어 발밑에 두고 바라보는 방향으로 돌린다.
// 바닥에 눕힌 Quad(FloorFan 셰이더, 그림자는 MeshRenderer에서 끔)다. 부모 스케일이 1이어야 크기가 맞는다.
public class AimPreview : MonoBehaviour
{
    [SerializeField] private SwingConfig swingConfig;   // 사거리 · 각도
    [SerializeField] private PlayerController player;   // 발 위치 · 바라보는 방향
    [SerializeField] private float heightOffset = 0.02f; // 바닥 깜빡임 방지 높이 (십자 0.04m보다 아래)

    private static readonly int AngleId = Shader.PropertyToID("_Angle");

    private void Start()
    {
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();

        // Quad 크기 = 사거리 × 2, 부채꼴 각도는 셰이더에 넘긴다
        // 재질 사본을 만들지 않게 MaterialPropertyBlock으로 이 렌더러에만 넣는다 (진한 금색 _Color도 같은 블록에 넣으면 됨)
        float size = swingConfig.hitRange * 2f;
        transform.localScale = new Vector3(size, size, 1f);

        MaterialPropertyBlock block = new MaterialPropertyBlock();
        meshRenderer.GetPropertyBlock(block);
        block.SetFloat(AngleId, swingConfig.hitAngle);
        meshRenderer.SetPropertyBlock(block);
    }

    private void LateUpdate()
    {
        // 플레이어 발밑에 붙인다
        transform.position = player.FootPosition + Vector3.up * heightOffset;

        // Quad를 바닥에 눕히고(+90° X) 위쪽이 바라보는 방향을 향하게 한다
        transform.rotation = Quaternion.LookRotation(player.Facing) * Quaternion.Euler(90f, 0f, 0f);
    }
}
