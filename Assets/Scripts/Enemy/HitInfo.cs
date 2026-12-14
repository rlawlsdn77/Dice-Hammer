// 적이 받는 피해 하나의 정보. 적 종류마다 막는 방법 · 약점이 달라서 피해 양만으로는 모자라다
// (방패병 가드는 5 강타 직접 타격으로 깨지고, 경호원 · 보스는 친 면 숫자를 본다).
public struct HitInfo
{
    public float damage;
    public int facePip;   // 해머 직접 타격이면 친 면 (1~6), 파생 피해(번개 연쇄 · 조합 효과 · 벽꽝)면 0

    // 파생 피해인지 (피해 숫자 색 · 면 효과 · 약점 판정)
    public bool IsDerived => facePip == 0;

    // 해머로 친 면 피해 (면 피해 · 2 연타 두 번째)
    public static HitInfo Direct(float damage, int facePip)
    {
        HitInfo hit = new HitInfo();
        hit.damage = damage;
        hit.facePip = facePip;
        return hit;
    }

    // 파생 피해 (3 번개 연쇄 · 조합 효과 · 벽꽝)
    public static HitInfo Derived(float damage)
    {
        HitInfo hit = new HitInfo();
        hit.damage = damage;
        return hit;
    }
}
