// 적 종류 (기획서 3-7). EnemyConfig.type으로 정하고, 풀은 종류마다 따로 미리 만든다
public enum EnemyType
{
    ChipGuard,        // 칩 경비원: 걸어와서 곤봉 내려치기
    CardShielder,     // 카드 방패병: 정면 가드 · 방패 밀치기
    RouletteRoller,   // 룰렛 굴리개: 거리 유지 → 선 예고 → 돌진
    DiceHeadBouncer,  // 주사위 머리 경호원: 머리 숫자와 같은 면이면 일격
}
