using DefaultNamespace;
using UnityEngine;
using UnityEngine.TextCore.Text;

[CreateAssetMenu(fileName = "PlayerStat", menuName = "Scriptable Objects/PlayerStat")]
public class PlayerStat : ScriptableObject
{
    [Header("Hp")]
    public int Hp;
    public int MaxHp;

    [Header("Speed")] 
    public float Speed;
    public float DashSpeed;
    
    [Header("Battle Stat")]
    public float Power;
    public float MaxPower;
    public float Defense;
    public float MaxDefense;
    public float AttackCoolDown;
    public float DefenseCoolDown;

    [Header("Resources")] 
    public Relic[] Relic;
    public float Chip;
    public float MaxChip;

    /*
     * # 플레이어 스탯 데이터 목록들 (IComponentData로 묶을지 SO로 묶을지 아직 미정이긴한데 지금은 SO로 묶기로 임시 결정)
     *
     * 체력, 최대체력, 기본 이동속도, 대시 이동속도
     * 공격력, 최대 공격력
     * 방어력, 최대 방어력
     * 공격 쿨다운 (망치 휘두르는 텀 == 상하좌우 화살표 입력 텀 == 공격속도)
     * 방어 쿨다운 (적에게 피격당했을 때 무적 시간)
     * 유물 (여러개)
     * 칩 (재화)
     *
     */



}
