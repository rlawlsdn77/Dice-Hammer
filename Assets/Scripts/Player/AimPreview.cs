using UnityEngine;

// 공격 범위 부채꼴을 플레이어 발밑에 두고, 지금 휘두르면 칠 방향(자동 조준 결과)으로 돌린다.
// 범위 안에 적이 있으면 진한 금색, 스윙 쿨다운 중이면 흐리게 그린다. 색 · 높이는 FeedbackConfig.
// 바닥에 눕힌 Quad(FloorFan 셰이더, 그림자는 MeshRenderer에서 끔)다. 부모 스케일이 1이어야 크기가 맞는다.
// Quad 크기(사거리 × 2)는 편집 중에 미리 넣어 둔다 (Bake).
public class AimPreview : MonoBehaviour, IBakeable
{
    [SerializeField] private SwingConfig swingConfig;         // 사거리 · 각도
    [SerializeField] private FeedbackConfig feedbackConfig;   // 색 · 높이
    [SerializeField] private PlayerController player;         // 발 위치 · 바라보는 방향
    [SerializeField] private PlayerSwing swing;               // 자동 조준 방향 · 범위 안 적 · 쿨다운

    private MeshRenderer meshRenderer;
    private MaterialPropertyBlock block;   // 각도 · 색을 넣는 블록. 재질 사본을 만들지 않으려고 씀 (블록은 저장이 안 돼서 플레이 중에 만듦)
    private Color shownColor;              // 지금 블록에 넣어 둔 색. 바뀔 때만 다시 넣는다

    // 편집 중: Quad 크기 = 사거리 × 2
    public void Bake()
    {
#if UNITY_EDITOR
        float size = swingConfig.hitRange * 2f;
        BakeUtility.SetLocalScale(transform, new Vector3(size, size, 1f));
#endif
    }

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    // 부채꼴 각도 · 처음 색을 셰이더에 넘긴다
    private void Start()
    {
        block = new MaterialPropertyBlock();
        meshRenderer.GetPropertyBlock(block);
        block.SetFloat("_Angle", swingConfig.hitAngle);
        block.SetColor("_Color", feedbackConfig.aimNormalColor);
        meshRenderer.SetPropertyBlock(block);
        shownColor = feedbackConfig.aimNormalColor;
    }

    private void LateUpdate()
    {
        // 1. 플레이어 발밑에 붙이고, 지금 휘두르면 칠 방향으로 돌린다 (Quad를 바닥에 눕히고(+90° X) 위쪽이 그 방향을 향하게)
        Vector3 aimDirection = swing.GetAimDirection(player.Facing);
        transform.position = player.FootPosition + Vector3.up * feedbackConfig.aimFanHeight;
        transform.rotation = Quaternion.LookRotation(aimDirection) * Quaternion.Euler(90f, 0f, 0f);

        // 2. 색: 범위 안에 적이 있으면 진한 금색, 쿨다운 중이면 흐리게
        Color color = feedbackConfig.aimNormalColor;
        if (swing.HasEnemyInFan(aimDirection))
            color = feedbackConfig.aimEnemyInFanColor;
        if (swing.CanSwing == false)
            color.a = feedbackConfig.aimCooldownAlpha;

        if (color != shownColor)
        {
            shownColor = color;
            block.SetColor("_Color", color);
            meshRenderer.SetPropertyBlock(block);
        }
    }
}
