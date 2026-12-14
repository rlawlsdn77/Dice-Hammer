using UnityEngine;

// 공격 범위 부채꼴을 플레이어 발밑에 두고, 지금 휘두르면 칠 방향(자동 조준 결과)으로 돌린다.
// 범위 안에 적이 있으면 진한 금색, 스윙 쿨다운 중이면 흐리게 그린다.
// 바닥에 눕힌 Quad(FloorFan 셰이더, 그림자는 MeshRenderer에서 끔)다. 부모 스케일이 1이어야 크기가 맞는다.
public class AimPreview : MonoBehaviour
{
    [SerializeField] private SwingConfig swingConfig;   // 사거리 · 각도
    [SerializeField] private PlayerController player;   // 발 위치 · 바라보는 방향
    [SerializeField] private PlayerSwing swing;         // 자동 조준 방향 · 범위 안 적 · 쿨다운
    [SerializeField] private float heightOffset = 0.02f; // 바닥 깜빡임 방지 높이 (십자 0.04m보다 아래)

    [Header("색 (셰이더 _Color)")]
    [SerializeField] private Color normalColor = new Color(1f, 0.85f, 0.2f, 1f);      // 평소 노란색
    [SerializeField] private Color enemyInFanColor = new Color(1f, 0.55f, 0.1f, 1f);  // 범위 안에 적이 있으면 진한 금색
    [SerializeField] private float cooldownAlpha = 0.3f;                              // 스윙 쿨다운 중 진하기 (1 = 그대로)

    private MeshRenderer meshRenderer;
    private MaterialPropertyBlock block;   // 각도 · 색을 넣는 블록. 재질 사본을 만들지 않으려고 씀
    private Color shownColor;              // 지금 블록에 넣어 둔 색. 바뀔 때만 다시 넣는다

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();

        // Quad 크기 = 사거리 × 2, 부채꼴 각도는 셰이더에 넘긴다
        float size = swingConfig.hitRange * 2f;
        transform.localScale = new Vector3(size, size, 1f);

        block = new MaterialPropertyBlock();
        meshRenderer.GetPropertyBlock(block);
        block.SetFloat("_Angle", swingConfig.hitAngle);
        block.SetColor("_Color", normalColor);
        meshRenderer.SetPropertyBlock(block);
        shownColor = normalColor;
    }

    private void LateUpdate()
    {
        // 1. 플레이어 발밑에 붙이고, 지금 휘두르면 칠 방향으로 돌린다 (Quad를 바닥에 눕히고(+90° X) 위쪽이 그 방향을 향하게)
        Vector3 aimDirection = swing.GetAimDirection(player.Facing);
        transform.position = player.FootPosition + Vector3.up * heightOffset;
        transform.rotation = Quaternion.LookRotation(aimDirection) * Quaternion.Euler(90f, 0f, 0f);

        // 2. 색: 범위 안에 적이 있으면 진한 금색, 쿨다운 중이면 흐리게
        Color color = normalColor;
        if (swing.HasEnemyInFan(aimDirection))
            color = enemyInFanColor;
        if (swing.CanSwing == false)
            color.a = cooldownAlpha;

        if (color != shownColor)
        {
            shownColor = color;
            block.SetColor("_Color", color);
            meshRenderer.SetPropertyBlock(block);
        }
    }
}
