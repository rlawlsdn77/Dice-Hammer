// 편집 중에 SO 값을 씬 · 프리팹에 미리 적용해 두는 컴포넌트 (크기 · 위치 · 글자 · 미리 만들어 둘 오브젝트).
// 플레이 중에 계산하거나 만들 필요가 없는 것은 여기서 한 번만 해 둔다.
// Editor/SceneBaker가 부른다: 메뉴 Tools → Dice Hammer → Bake, 플레이를 켜기 직전, 빌드 직전.
// Bake 안은 #if UNITY_EDITOR로 감싸서 빌드에는 빈 함수로 들어간다.
public interface IBakeable
{
    void Bake();
}
