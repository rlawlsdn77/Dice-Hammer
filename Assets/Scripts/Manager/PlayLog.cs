using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// 플레이테스트 기록. 판이 끝날 때(클리어 · 쓰러짐 · Q로 끔) CSV 파일에 한 줄을 붙인다 (Application.persistentDataPath/playlog.csv).
// 웨이브별 걸린 시간 · 도달한 웨이브 · 면 1~6을 친 수 · 조합 · 잭팟 · 피버 수 · 받은 피해 · 대시 수 · 그때의 테스트 설정 · 개발 키를 썼는지.
// 에디터에서 한 판도 남으므로 build 칸(editor · dev · release)으로 가른다.
public class PlayLog : MonoBehaviour
{
    [SerializeField] private PlaytestConfig playtestConfig;
    [SerializeField] private RunManager runManager;
    [SerializeField] private PlaytestTools playtestTools;
    [SerializeField] private PlayerDice playerDice;
    [SerializeField] private PlayerSwing playerSwing;
    [SerializeField] private CheerGauge cheerGauge;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerController playerController;

    private readonly int[] faceCounts = new int[6];   // 면 1 ~ 6을 친 수 (헛스윙 포함)
    private float[] waveTimes;                        // 웨이브별 걸린 시간 (초). 0 = 클리어 못 함
    private int pairCount;                            // 조합이 터진 수 (잭팟 포함)
    private int jackpotCount;
    private int feverCount;
    private int dashCount;
    private float damageTaken;                        // 체력이 깎인 양 합 (보호막 · 무적으로 막은 것은 빼고)

    // 기록 파일 경로
    public string FilePath => Path.Combine(Application.persistentDataPath, playtestConfig.logFileName);

    private void Awake()
    {
        waveTimes = new float[playtestConfig.logWaveColumns];
    }

    private void Start()
    {
        runManager.OnWaveCleared += OnWaveCleared;
        runManager.OnRunEnded += OnRunEnded;
        playerDice.OnRolled += OnRolled;
        playerSwing.OnPairBreak += OnPairBreak;
        cheerGauge.OnFeverStarted += OnFeverStarted;
        playerHealth.OnHurt += OnHurt;
        playerController.OnDashed += OnDashed;
    }

    private void OnDestroy()
    {
        runManager.OnWaveCleared -= OnWaveCleared;
        runManager.OnRunEnded -= OnRunEnded;
        playerDice.OnRolled -= OnRolled;
        playerSwing.OnPairBreak -= OnPairBreak;
        cheerGauge.OnFeverStarted -= OnFeverStarted;
        playerHealth.OnHurt -= OnHurt;
        playerController.OnDashed -= OnDashed;
    }

    private void OnWaveCleared(int waveNumber, float waveTime)
    {
        if (waveNumber <= waveTimes.Length)
            waveTimes[waveNumber - 1] = waveTime;
    }

    // 굴린 뒤 가운데 면 = 이번 스윙에 친 면
    private void OnRolled(DiceFaces faces)
    {
        faceCounts[faces.Center - 1]++;
    }

    private void OnPairBreak(bool isJackpot)
    {
        pairCount++;
        if (isJackpot)
            jackpotCount++;
    }

    private void OnFeverStarted()
    {
        feverCount++;
    }

    private void OnHurt(float amount)
    {
        damageTaken += amount;
    }

    private void OnDashed()
    {
        dashCount++;
    }

    // 판이 끝났을 때 한 줄을 붙인다. 파일이 없으면 머리줄부터 쓴다. 쓰다 실패해도 게임은 그대로 (경고만)
    private void OnRunEnded(RunResult result)
    {
        try
        {
            if (File.Exists(FilePath) == false)
                File.WriteAllText(FilePath, BuildHeader() + "\n", Encoding.UTF8);
            File.AppendAllText(FilePath, BuildRow(result) + "\n", Encoding.UTF8);
            Debug.Log("[PlayLog] 플레이 기록을 남겼습니다: " + FilePath);
        }
        catch (IOException exception)
        {
            Debug.LogWarning("[PlayLog] 플레이 기록을 못 남겼습니다: " + exception.Message);
        }
    }

    private string BuildHeader()
    {
        StringBuilder header = new StringBuilder("date,build,run,result,wave_reached,total_sec");
        for (int i = 0; i < waveTimes.Length; i++)
            header.Append(",wave").Append(i + 1).Append("_sec");
        for (int i = 0; i < faceCounts.Length; i++)
            header.Append(",face").Append(i + 1);
        header.Append(",pairs,jackpots,fevers,damage_taken,dashes,view_height,swing_cooldown,dev_keys");
        return header.ToString();
    }

    private string BuildRow(RunResult result)
    {
        CultureInfo invariant = CultureInfo.InvariantCulture;
        StringBuilder row = new StringBuilder();
        row.Append(System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", invariant));
        row.Append(',').Append(GetBuildName());
        row.Append(',').Append(runManager.RunName);
        row.Append(',').Append(result.ToString().ToLowerInvariant());
        row.Append(',').Append(runManager.ReachedWave);
        row.Append(',').Append(runManager.RunElapsedTime.ToString("0.0", invariant));

        foreach (float waveTime in waveTimes)
        {
            row.Append(',');
            if (waveTime > 0f)
                row.Append(waveTime.ToString("0.0", invariant));
        }
        foreach (int count in faceCounts)
            row.Append(',').Append(count);

        row.Append(',').Append(pairCount);
        row.Append(',').Append(jackpotCount);
        row.Append(',').Append(feverCount);
        row.Append(',').Append(damageTaken.ToString("0", invariant));
        row.Append(',').Append(dashCount);
        row.Append(',').Append(playtestTools.ViewHeight.ToString("0.0", invariant));
        row.Append(',').Append(playtestTools.SwingCooldown.ToString("0.0", invariant));
        row.Append(',').Append(playtestTools.HasUsedDevKeys ? 1 : 0);
        return row.ToString();
    }

    private static string GetBuildName()
    {
        if (Application.isEditor)
            return "editor";
        if (Debug.isDebugBuild)
            return "dev";
        return "release";
    }
}
