using UnityEngine;
using UnityEngine.Rendering;

// 공격 범위 부채꼴 (기획서 3-4 "공격 범위 미리보기")
// 바닥에 눕힌 Quad(DiceHammer/AimFan 셰이더)를 플레이어 발밑에 두고 바라보는 방향으로 돌린다.
// 아직 없는 것: 적 감지(범위 안에 적이 있으면 진한 금색), 자동 조준. 지금은 Facing 방향 그대로.
[RequireComponent(typeof(MeshRenderer))]
public class AimPreview : MonoBehaviour
{
    private static readonly int AngleId = Shader.PropertyToID("_Angle");

    [SerializeField] private PlayerController player;                 // 사거리 · 각도는 player.swingConfig에서 읽음
    [SerializeField] private float heightOffset = 0.02f;              // 바닥 위로 살짝 띄워 깜빡임(z-fighting) 방지

    private MeshRenderer meshRenderer;
    private MaterialPropertyBlock propertyBlock;

    private void Reset()
    {
        player = FindFirstObjectByType<PlayerController>();
    }

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
        ApplyShape();
    }

    private void OnValidate()
    {
        ApplyShape();
    }

    private void LateUpdate()
    {
        if (player == null || player.characterController == null)
            return;

        // 플레이어 피벗은 몸 가운데라서 CharacterController 아래쪽(발)에 붙인다
        Bounds body = player.characterController.bounds;
        transform.position = new Vector3(body.center.x, body.min.y + heightOffset, body.center.z);

        // Quad를 바닥에 눕히고(+90° X) 위쪽(UV +V)이 바라보는 방향을 향하게 한다
        transform.rotation = Quaternion.LookRotation(player.Facing) * Quaternion.Euler(90f, 0f, 0f);
    }

    // SwingConfig의 사거리(hitRange) · 각도(hitAngle)를 Quad 크기와 셰이더에 넘긴다
    // 에디터에서는 이 컴포넌트를 고칠 때만 다시 적용되고, 플레이 시작 때는 항상 적용된다
    private void ApplyShape()
    {
        if (player == null || player.swingConfig == null)
            return;
        float range = player.swingConfig.hitRange;
        float angle = player.swingConfig.hitAngle;

        // 부모 스케일이 1이라고 가정 (스케일 있는 오브젝트의 자식으로 두지 말 것)
        float size = range * 2f;
        transform.localScale = new Vector3(size, size, 1f);

        if (meshRenderer == null)
            meshRenderer = GetComponent<MeshRenderer>();
        if (propertyBlock == null)
            propertyBlock = new MaterialPropertyBlock();

        meshRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat(AngleId, angle);
        meshRenderer.SetPropertyBlock(propertyBlock);
    }
}
