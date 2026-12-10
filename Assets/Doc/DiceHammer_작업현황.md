# 🛠 Dice Hammer 작업 현황

> **목표 문서는 `DiceHammer_게임기획서.md`입니다.** 이 문서는 기획서 기준으로 지금 어디까지 왔는지, 다음에 무엇을 할지, 기획서와 어긋난 곳이 어디인지를 적습니다. 괄호 안의 `3-3` 같은 번호는 기획서 절 번호입니다.
>
> 기준 시점: 2026-12-11 · 커밋 `9fa8193`(대시 시작) + 커밋 전 변경(7절 맨 아래 "—" 줄: 대시 고침 · 대시 키 `Space` · 템플릿 입력 액션 삭제 · 붙은 적 판정 · 대시 적 통과 · `Enemy` 레이어 · `UI_Pair` 이름)
> **프로토타입 우선(12-10):** 2주차 플레이테스트에 꼭 필요한 최소만 만들고, 디테일한 기능 · 연출은 보류합니다. 보류 목록은 4-4.
> 커밋 메시지가 아니라 **커밋별 실제 변경 파일과 현재 프로젝트(스크립트 · 씬 · 에셋 · 설정)를 직접 확인**해서 작성했습니다.
> **Synty 에셋 필요:** 씬 · 캐릭터 · 해머 · 아레나가 Synty POLYGON Casino · Generic을 씁니다. 저장소에는 없으니(`.gitignore`) **PC마다 Package Manager → My Assets에서 두 패키지를 임포트**하거나 `Assets/Synty/` 폴더를 `.meta`와 같이 복사하세요(6-1).
> **Claude에게 (어느 PC · 세션에서든):** 이 문서를 확인 · 검수 · 요약하라는 요청에 답할 때는 **맨 앞에** Synty 임포트를 알려 주세요. `Assets/Synty/PolygonCasino`와 `Assets/Synty/PolygonGeneric`이 있는지 먼저 보고, **없으면** "이 PC에 Synty 에셋이 없어서 씬 · 캐릭터 · 해머 · 아레나가 비거나 분홍색으로 보입니다"와 임포트 방법(Unity 같은 계정 → Window → Package Manager → My Assets → POLYGON Casino · POLYGON Generic 둘 다 임포트, 경로는 기본 `Assets/Synty/`. 또는 다른 PC의 `Assets/Synty/` 폴더와 `Assets/Synty.meta`를 Unity를 열기 전에 복사)을, **있으면** "Synty 에셋 있음(PolygonCasino · PolygonGeneric)" 한 줄을 적습니다.
> **Unity CLI(`unity`)가 설치되어 있으니, 열린 에디터를 명령줄로 조작해서 구현 및 검수(컴파일 · 씬 수정 · 플레이 모드 확인)가 가능합니다.** 사용법은 6절 참고 메모.
> 개발 시작 2026-12-03 (6주 예정) → 지금 2주차(12/10~). **2주차 플레이테스트(기획서 7)는 12/15 마감, Unity 빌드로 합니다.** 이번 주는 주말도 작업합니다(일정은 4절).
> 코드 이름 · 폴더 구조는 **지금 프로젝트 코드가 기준**이고, 기획서도 그에 맞춰 고쳤습니다 (2026-12-08, 5-1 결정 사항).

---

# 1. 한눈에 보기

| 항목 | 지금 | 기획서 목표 |
|---|---|---|
| 엔진 · 렌더 | Unity 6000.3.15f1 · URP 17.3.0 (PC_RPAsset 사용) | Unity 6.3 LTS + URP (1) |
| 씬 | `Assets/Scenes/Dice.unity` 1개 (시험용, 빌드 목록에도 이것만 있음) | `Title` · `Arena` (5) |
| 카메라 | ✅ 정사영 50° · 방위 0°(화면 오른쪽 = +X, 위 = +Z), 화면 세로 15m, 데드존(8m × 4.5m) 밖으로 나갈 때만 따라감 (`CameraFollow`) | 정사영 50° · 방위 0°, 화면 세로 15m, 데드존 추적 (3-2) |
| 핵심 루프 | WASD 이동 + `Space` 대시 + 방향키로 즉시 스윙(주사위 굴림 · 해머 휘두르기 · 부채꼴 판정 · 조합 판정) + 발밑 숫자 5칸 + 공격 범위 부채꼴 | 타격 → 웨이브 → 판 (2) |
| 전투 | 스윙 0.3초(선딜 · 판정 · 후딜) · 쿨다운 1초 · 부채꼴 판정(맞은 적 모음) · 조합 판정(무작위 짝, 램프 · 잭팟). 결과는 로그로만. 피해 · 체력 · 면 효과 · 조합 효과 없음 | 면 효과 6종 · 조합 3종 (3-4, 3-5) |
| 적 · 보스 | `Monster.prefab`(칩 경비원 모델 + CharacterController + `Enemy`: 플레이어 쫓기만) + 씬 `Enemy_Pool`(`EnemyPool`, 테스트 키 O 꺼내기 · P 돌려놓기 · F1 · F2 수 로그). 적 레이어 `Enemy`(대시 통과용, 12-11). 체력 · 공격 · 웨이브 없음 | 적 4종 + 금테 엘리트 · 딜러 (3-7, 3-8) |
| 화면 HUD | 임시 UGUI `Canvas` + `UI_Pair`(지금 짝 3개를 글자로 표시). UI Toolkit 시험용 `UI` 오브젝트(색 상자 4개)는 **꺼져 있음** | 램프 · 체력 · 게이지 등 (3-12) |
| 아트 | Synty 에셋 적용(12-10): 플레이어 도박꾼 · 적 칩 경비원(팔 내린 자세로 고친 변형 프리팹, 애니메이션 없음) · 해머(금괴 머리 + 큐 손잡이 + 주사위) · 아레나(초록 펠트 팔각형 · 레일 · 카지노 카펫 · 관중 · 슬롯머신 · 테이블 · 네온) | 카지노 지하 격투장 (1, 3-2) |

**MVP까지 진행도 (대략):** 카메라 · 화면 기준 이동 ✅ · 십자 굴림 규칙 ✅ · 스윙(`PlayerSwing`: 단계 · 쿨다운 · 버퍼 · 판정 · 해머 동작) ✅ · 조합 판정 `PairTracker`(스윙에 연결) ✅ · 발밑 숫자 표시 ✅(색 · 아이콘 · 금색 칸 · 그리는 순서 제외) · 공격 범위 표시 ✅(적 감지 제외) · 플레이어 · 스윙 · 조합 수치 SO ✅ · 대시 🟡(무적 · 후딜 끊기 제외) · 피해 · 체력 · 면 효과 · 나머지 MVP 항목(6) 시작 전.

---

# 2. 지금까지 만든 것

## 2-1. 스크립트

| 파일 | 하는 일 | 기획서 대응 | 상태 |
|---|---|---|---|
| `Scripts/DiceHammer.asmdef` | 게임 스크립트 어셈블리 (`Scripts/` 아래 전부). 참조: Input System · TextMesh Pro | — | ✅ 처음엔 테스트 어셈블리가 게임 코드를 참조하려고 만듦. 테스트 삭제(2026-12-09) 뒤에도 컴파일 단위로 유지 |
| `Scripts/Player/Dice.cs` | `DiceFaces`(가운데 · 오른쪽 · 위 3면만 저장, 반대 면 = 7 − 면) + `Dice.Roll(faces, dir)` 순수 함수 + 시작 면 `Dice.Start`(1 · 오른쪽 3 · 위 5) + `Directions`(위 · 오른쪽 · 아래 · 왼쪽) · `FaceAt(faces, dir)` + 차지 섞기 `ShuffleTo(faces, newCenter, rotation)` | `Dice` · `DiceFaces` (3-3, 3-6) | ✅ 굴림 규칙 · 시작 면 · 차지 섞기 기획서와 같음. `ShuffleTo`는 차지 스윙(보류)에서 쓸 것이라 지금은 쓰는 곳 없음 |
| `Scripts/Player/PairTracker.cs` | 조합 관련 전부: enum `PairEffectType`(연쇄 폭발 · 벽꽝 · 감전 보호막), 짝 `DicePair`(두 면 + 효과, `IsPairOf`), 그리고 일반 클래스 `PairTracker`(두 번 전 면 · 직전 면 기록, 조합 판정 `TryBreak(면, 적중, out 잭팟)` → 터진 칸 번호 또는 -1, 램프 3칸, 잭팟 · 8초 잠금 `Tick`, 금색 칸 `GetGoldCells`). **지금 짝 3개를 자기가 들고 있음**: 판 시작(`Reset`) · 잭팟 때 `RollPairs`로 6면을 섞어 2개씩 묶음(15가지, 직전과 같은 나눔이면 다시 섞음, 합 7 짝도 나옴), 효과는 `PairConfig.slotEffects`의 칸 효과. 뽑을 때마다 `OnPairsRolled` 이벤트 | `PairTracker` (3-3, 3-5) | 🟡 로직 ✅, `PlayerSwing`이 판정 끝에 `TryBreak`를 부름 ✅. `GetPair` · `OnPairsRolled`는 `UI_Pair`(짝 숫자 표시)가 씀 ✅. 아직 안 쓰는 것: `GetGoldCells`(`CrossNetView` 금색 칸) · `IsLampOn`(`PairLampView` 램프 UI) |
| `Scripts/SO/PairConfig.cs` | 잭팟 잠금 8초, 램프 칸 효과 `slotEffects`(① 연쇄 폭발 · ② 벽꽝 · ③ 감전 보호막, 순서 = 램프 칸). 짝 숫자는 여기 없고 `PairTracker`가 뽑음(12-10) | `PairConfig` (5) | ✅ `PairConfig.asset`을 `PlayerDice`가 씀. 램프 색(금색 · 보라 · 연두)은 램프 UI 때 추가 |
| `Scripts/UI/UI_Pair.cs` | (직접 만든 스크립트) 이번 판의 짝 3개를 TMP 글자 3개(`Canvas` 아래)에 "1번 짝 : a / b"로 표시. `playerDice` 칸으로 `PlayerDice`를 받아 `PairTracker.GetPair`를 읽고, `OnPairsRolled`(판 시작 · 잭팟)마다 다시 그림(12-10, `PairConfig.pairs`에서 바꿈). 글자 칸 이름 `pair1Text` ~ `pair3Text`(12-11 `Pair_1` ~ `Pair_3`에서 바꿈, `FormerlySerializedAs`로 씬 연결 유지) | 램프 UI 전 임시 | 🟡 UGUI Canvas(HUD 방향은 UI Toolkit, 2-4). 램프 UI `PairLampView`를 만들면 정리 |
| `Scripts/Player/PlayerDice.cs` | 주사위 상태 보관(`Dice.Start`에서 시작), `Roll(dir)`에서 굴리고 `OnRolled` 이벤트 발생. `PairConfig`를 받아 `PairTracker`를 만들어 보관하고 매 프레임 `Tick`(잠금 시간) | `PlayerDice` (3-3, 5) | ✅ `Roll`은 `PlayerSwing`이 스윙 시작 때 부름 |
| `Scripts/Player/CrossNetView.cs` | `OnRolled`를 구독해서 발밑 다섯 칸(TMP)에 숫자 표시. 켜질 때 시작 면을 한 번 그림. 칸 크기는 `PlayerConfig.crossCellSize`(0.8m)를 읽어 `DiceUI` 배율로 맞춤(배율 1 = 칸 1.5m). 십자는 돌리지 않음(카메라 방위 0°라 ↑ 칸 = +Z = 화면 위, 12-10). `PlayerConfig`는 자기 칸으로 받음 | `CrossNetView` (3-3) | 🟡 숫자만. 짝 색 · 아이콘 · 금색 칸 · 튀어오름 · 그리는 순서 없음 |
| `Scripts/Camera/CameraFollow.cs` | 정사영 카메라. 내려다보는 각 · 화면 세로는 `PlayerConfig`(`cameraPitch` 50 · `viewHeight` 15)에서 읽고, 방위는 0°(회전 (50°, 0, 0)). 화면 오른쪽 = +X, 화면 위 = +Z라 데드존은 월드 x · z로 바로 계산(12-10). **데드존**(바닥 기준 가로 `deadZoneWidth` 8m × 세로 `deadZoneDepth` 4.5m): 플레이어가 상자 안에서 움직이면 카메라는 가만히, 밖으로 나간 만큼만 따라감(`LateUpdate`). 에디터에서 데드존을 초록 상자로 그림(`OnDrawGizmos`, 편집 중에는 플레이어 발밑, 플레이 중에는 지금 데드존 자리) | 카메라 (3-2) | 🟡 설정 '가깝게' · '넓게' 전환, 화면 흔들림 없음 |
| `Scripts/Player/PlayerController.cs` | 플레이어 입력 담당. `Update`에서 `UpdateDash` → `UpdateMove`(대시 중에는 건너뜀) → `RotateBody` → `UpdateSwing` 순서(이동을 먼저 해야 이번 프레임에 바꾼 방향으로 휘두름). **`UpdateDash`**(12-11): `Dash`(`Space`)를 누른 순간(`WasPressedThisFrame`) + 대시 쿨다운 0.8초 끝 + 스윙 중 아님이면 시작. 방향 = 이동 입력(8방향), 없으면 `Facing`, 대시 방향을 `Facing`으로 삼음. 누른 프레임은 시작만 하고 다음 프레임부터 `dashDuration` 0.2초 동안 `dashDistance` 3.5m를 같은 속도로 `CharacterController.Move`(레일에 막힘). **대시 중에는 적을 통과**(12-11): 시작할 때 `characterController.excludeLayers = dashPassLayers`(씬에서 `Enemy`), 끝나면 되돌리고 적과 겹쳐 있으면 `PushOutOfDashPassLayers`가 겹친 만큼 밀어냄(적 → 플레이어 방향, 중심이 같으면 대시 방향. `CharacterController`끼리는 겹친 채로 서로 밀어내지 않아서 필요). 마지막 프레임은 0.2초 안에 든 시간만큼만 움직여서 프레임레이트와 상관없이 정확히 3.5m. 대시 중인지는 `IsDashing`. 대시 중에는 스윙하지 않고 누른 방향키를 대시가 끝날 때까지 버퍼에 둠(버퍼 시간이 흐르지 않음). **`UpdateSwing`**: 방향키 `Roll`(2D 합성) 바인딩 키를 하나씩 읽음(누른 채 다른 키 · 나중에 누른 키 우선), 입력 버퍼 0.2초(`SwingConfig.inputBufferTime`, 버퍼는 방향 하나 — `(0, 0)`이면 비어 있음), `PlayerSwing.CanSwing`(쿨다운 1초 끝)이면 `PlayerSwing.Swing(방향, Facing)`을 부르고(휘두를 방향을 넘겨줌. 자동 조준은 여기서 고름, 12-11), 끝에 `PlayerSwing.Tick()`으로 스윙을 진행시킴(이동 · 스윙의 매 프레임 순서가 이 `Update` 한 곳에서 정해짐. 잭팟 잠금 시간은 `PlayerDice.Update`가 따로 줄임). **`UpdateMove`**: 입력 → 바라보는 방향 → 이동 순서(모델 회전은 `RotateBody`, 12-11). WASD 이동(`ToFloorDirection`: 입력 (x, y) → 바닥 (x, 0, y), W = 화면 위 = +Z) (CharacterController, `moveSpeed`, 가속 `moveAcceleration` · 감속 `moveDeceleration`, 스윙 중 `swingMoveSpeedRate` 30%), `body`를 바라보는 방향으로 회전(`RotateBody`, `turnSpeed`, 대시 중에도 돎), `Facing`(마지막 이동 방향을 **8방향**으로 맞춤: `SnapTo8Directions`가 `Atan2` 각도를 45° 단위로 반올림해 바닥 방향으로 돌려줌 — 이동 · 대시가 같이 씀, 입력 없음 기준은 상수 `InputDeadZone` 0.1, 처음엔 +Z(화면 위), 스윙 중에는 안 바뀜), `FootPosition`(CharacterController 바닥 가운데) | `PlayerController` (3-1, 3-2) | 🟡 중력 없음. 대시 무적 0.15초(체력 작업 때) · 후딜을 대시로 끊기 없음. 기획서 5절의 `PlayerDash`는 따로 만들지 않고 여기 `UpdateDash`로 둠(5-1). 스윙 중인지는 `PlayerSwing.IsSwinging`으로 봄. `body` = `Player/Body`(모델 · 해머가 붙어 있음) |
| `Scripts/Player/AimPreview.cs` | 바닥 부채꼴 Quad를 `player.FootPosition` + 0.02m에 두고 `Facing` 방향으로 돌림. 사거리 · 각도는 자기 칸의 `SwingConfig`(`hitRange` 2.2 · `hitAngle` 90)에서 읽어 시작할 때 Quad 크기 · 셰이더에 넘김(각도는 `MaterialPropertyBlock`으로 넣어 재질 사본을 만들지 않음, 12-11. 플레이 중에 값을 바꾸면 다시 시작해야 반영) | `AimPreview` (3-4) | 🟡 적 감지(진한 금색), 자동 조준 없음 |
| `Scripts/Player/PlayerSwing.cs` | 스윙 동작 · 판정 · 조합만(자기 `Update` 없음). `PlayerController`가 `Swing(칸 방향, 휘두를 방향)`으로 시작하고(12-11부터 `PlayerController`를 참조하지 않음) `Tick()`으로 매 프레임 진행시킴. 쿨다운 1초는 `CanSwing`으로 알려 줌. 스윙 시작 때 `PlayerDice.Roll` → 선딜 0.1 → 판정 0.05(부채꼴에 몸이 걸친 적을 모음: `OverlapSphereNonAlloc`(버퍼 64칸 재사용, `hitLayers` = 씬에서 `Enemy`만, 12-11) 후 적까지 거리가 사거리 + **적 반경**(`Enemy.Radius`) 안이고, 각도가 반각 45° + 몸이 차지하는 각도 `asin(반경 / 거리)` 안인지. 바닥 부채꼴보다 적 반경만큼 넓음, 12-11) → 판정 끝에 `PairTracker.TryBreak`(헛스윙이면 기록만) → 후딜 0.15. 해머 동작은 **애니메이션**: `Swing`에서 `hammerAnimator.Play("Swing", 0, 0f)`만 부름(12-10, 코드로 돌리던 `Slerp` 삭제. 클립은 2-3 `Assets/Art/Animation/`). 재생 전에 `hammerAnimator.speed = 클립 길이 / SwingDuration`으로 클립 전체 길이를 스윙 시간에 맞춤(`hammerSwingClip` 칸, 12-11). 휘두르는 방향 = 넘겨받은 `facing` | `PlayerSwing` (3-1, 3-4) | 🟡 맞은 적 수 · 조합 · 잭팟은 `Debug.Log`로만. 피해 · 면 효과 · 자동 조준 없음. 대시 중 버퍼는 `PlayerController.UpdateSwing`이 처리 |
| `Scripts/SO/PlayerConfig.cs` + `PlayerConfig.asset` | 이동 · 대시(`dashDistance` 3.5 · `dashDuration` 0.2 · `dashCooldown` 0.8, 12-11) · 카메라(`cameraPitch` 50 · `viewHeight` 15) · 십자 칸 크기 (기획서 값). 카메라 방위 `cameraYaw`와 화면 ↔ 월드 변환 함수는 12-10에 지움(방위 0°라 필요 없음) | `PlayerConfig` (4-1, 5) | ✅ 쓰는 값만 있음(12-09 정리). 체력 · 대시 무적 · 설정 화면 값은 그 기능 때 기획서 5절 값으로 추가 |
| `Scripts/SO/SwingConfig.cs` + `SwingConfig.asset` | 판정 · 스윙 단계 · 쿨다운 · 입력 버퍼 (`hitRange` 2.2 · `hitAngle` 90 · `windupTime` 0.1 · `activeTime` 0.05 · `recoveryTime` 0.15 · `swingCooldown` 1(스윙 전체 시간보다 길어야 함. 짧으면 앞 스윙의 조합 기록이 빠짐) · `inputBufferTime` 0.2), 스윙 전체 시간 `SwingDuration`(세 단계 합 0.3) | `SwingConfig` (4-1, 5) | ✅ 쓰는 값만 있음. 자동 조준 · 차지 · 환호 스윙 값은 그 기능 때 추가 |
| `Scripts/Monster/Enemy.cs` | 적 기본 클래스. **CharacterController**로 대상(플레이어)을 `EnemyConfig.speed`로 쫓아가고 `EnemyConfig.attackRange` 안이면 멈춤. `Spawn(위치, 대상)`으로 풀에서 꺼낼 때 위치 · 대상을 정함 (중력 없음, 적끼리는 콜라이더에 막혀 겹치지 않음) | `Enemy` (3-7, 5) | 🟡 이동만. 몸 반경 `Radius`(CharacterController 반경, 스윙 판정용, 12-11). `Monster.prefab`(루트 레이어 `Enemy`)에 붙어 있음. 체력 · 공격 · 피격 · 상태 머신 없음. 적 4종이 상속할 예정 |
| `Scripts/Monster/EnemyPool.cs` | 적 풀. 시작할 때 `poolCount`개를 만들어 꺼 두고(기다리는 적 · 나와 있는 적 둘 다 `List`, 꺼낼 때는 기다리는 적의 맨 뒤에서), `Get(위치)`로 꺼내고 `Return(적)`으로 돌려놓음. **`poolCount`가 동시에 나올 수 있는 최대 수**: 다 나와 있으면 더 만들지 않고 `Get`이 `null`을 돌려줌(웨이브에서 받을 때 `null` 확인 필요). 쫓아갈 플레이어는 씬에서 `player` 칸에 연결해 두고 꺼낼 때 넘김. 테스트 키 O(반지름 8m 안에 꺼냄) · P(마지막 적 돌려놓기) · F1(나와 있는 적 수 로그) · F2(기다리는 적 수 로그) | 오브젝트 풀 (5) | 🟡 적 전용. 죽을 때 `Return`을 부르는 곳은 아직 없음(체력 작업 때). 테스트 키는 웨이브 작업 때 지움 |
| `Scripts/SO/EnemyConfig.cs` + `EnemyConfig_ChipGuard.asset` | 적 기본 수치 `speed` · `attackRange`. 적 종류마다 에셋 1개, 지금은 칩 경비원(4-3: 3.5m/s · 1.2m) | `EnemyConfig` ×4 (4-3, 5) | 🟡 쓰는 값만 있음(12-09 정리). 체력 60 · 공격 10(4-3) · 예고 시간 · 간격 · 칩 · 점수는 칩 경비원 작업 때 추가. 여러 적이 같이 쓰는 에셋이라 최대 체력(`maxHp`)만 여기 두고, 지금 체력은 체력 작업 때 `Enemy`에 추가(지금 `Enemy`에는 체력 없음) |
| `Editor/DefaultFontSetup.cs` | NotoSansKR을 TMP 기본 폰트로 지정 (폰트 에셋이 없으면 자동 생성, 메뉴 Tools → Font) | 한국어 (1) | ✅ TMP Settings에 반영되어 있음 |

## 2-2. 씬 `Dice.unity` 구성

| 오브젝트 | 내용 |
|---|---|
| `Env/Arena` | 아레나 '세븐스 핏'(12-10, 원점 중심). `Floor_Felt`(지름 24m 팔각형 = 변의 중심까지 12m, 메시 `Mesh_ArenaFloor`, `Mat_ArenaFelt`) · `Floor_Carpet`(80m Plane, `Mat_CasinoCarpet`) · `Rails`(8칸, 높이 0.8m = 나무 받침 0.55 + 가죽 쿠션 0.25, 안쪽 면이 12m, 칸마다 **BoxCollider** = 벽) · `RailPosts`(모서리 기둥) · `Stanchions`(먼 쪽 줄 기둥) · `Spectators`(관중 21명: Synty 캐릭터 팔 자세만 고침 — 내림 · 한 팔 · 두 팔 환호) · `Walls`(먼 쪽 두 면 벽) · `Neon`(네온 간판 · 큰 카지노 간판) · `Props`(슬롯머신 · 운명의 바퀴 · 테이블 4개, 가까운 쪽은 칩 · 돈 더미만) · `NeonLights`(분홍 · 청록 점광원 4개). **키 큰 물건은 화면 위쪽(+X · +Z, 먼 쪽)에만** 둠(카메라가 +X+Z를 보므로 아래쪽에 두면 아레나를 가림). 바닥에는 콜라이더 없음(중력이 없어 필요 없고, 있으면 캐릭터가 0.08m 떠오름). 스폰 지점 8곳은 웨이브 때 카메라 방위 0°에 맞춰 장식(관중 · 줄 기둥 · 벽 · 네온 · 소품 · 네온 조명)을 원점 기준 −45° 옮김(12-10, 먼 쪽 = +Z). 펠트 · 레일 · 레일 기둥은 정팔각형이라 그대로 |
| `Env/Room` (꺼짐) | 임시 방. 회전 0 (12-10, 카메라 방위 0°에 맞춤). `Plane`(40m × 40m, `Mat_Plane`, MeshCollider) + ProBuilder `Pipe`. 아레나로 바꾸면서 끔(12-10) |
| `Env/Light` | Directional Light + Spot Light |
| `Player_Root/Player` | CharacterController(높이 2, 아래 끝이 바닥 y 0에 닿게 월드 y 1.0. 중력 없음. **계단 높이 0**(12-10, 레일을 밀면 조금씩 올라타서)). 캡슐 메시는 삭제(12-10, 모델은 `Body/Model`) + `PlayerController`(`PlayerConfig` · `SwingConfig` · `body` 연결, `dashPassLayers` = `Enemy`) + `PlayerDice`(`PairConfig`) + `PlayerSwing`(`SwingConfig` · `hammerAnimator` = `Body/Hammer`의 Animator) |
| `Player/Body` | 빈 오브젝트. `PlayerController.body`로 연결되어 `Facing` 쪽으로 초당 1080° 돎. 자식 `Model`(`PlayerModel.prefab`, 위치 (0, −1, 0) = 발이 바닥) · `Hammer`(프리팹) = 모델 오른손이 쥐는 자리 (0.4, −0.03, 0.39), 쉬는 자세로 회전 (20°, 0°, −10°). `Hammer` 루트의 Animator(`AC_Hammer`)가 평소엔 `Idle`(쉬는 자세 고정), 스윙 때 `Swing` 클립으로 루트를 돌림 |
| `Player/DiceUI` | 발밑 숫자 5칸 + `CrossNetView`. `DiceQuad_Center` · `_Up` · `_Right` · `_Down` · `_Left`(`Mat_Dice` 어두운 회색, 콜라이더 없음, 배율 1.5, 회전 X 90°) 안에 TextMeshPro 3D(`Center`·`Up`·`Right`·`Down`·`Left`, 흰색). **가운데 칸이 `DiceUI` 원점**이고 위 · 오른쪽 · 아래 · 왼쪽 칸이 +Z · +X · −Z · −X로 1.5 간격(틈 없음). `DiceUI` 위치 (0, −0.96, 0) = 발 + 0.04m(부채꼴보다 위), 배율 0.533으로 칸 0.8m · 십자 전체 2.4m, 회전 0(카메라 방위 0°라 돌리지 않음, 12-10) |
| `Player_Root/Aim` | `AimPreview`(`SwingConfig` · `player` 연결) + `Mat_AimFan`, MeshRenderer 그림자 드리기 · 받기 끔(12-10, 코드에서 씬으로 옮김) (사거리 · 각도는 `SwingConfig`. 높이는 발 + 0.02m로 십자(발 + 0.04m)보다 아래) |
| `Camera/Main Camera` | 정사영(크기 7.5 = 화면 세로 15m) + `CameraFollow`(`PlayerConfig` · `target` = `Player` 연결, 데드존 8 × 4.5m, 거리 30m). 회전 (50°, 0, 0) = 방위 0°(12-10). 부모 `Camera`는 위치 · 회전 0 |
| `Enemy_Pool` | `EnemyPool` (`player` = `Player` 연결, `poolCount` 30 = 최대 30마리, `enemyPrefab` = `Assets/Art/Prefab/Monster.prefab`: 칩 경비원 모델 + CharacterController + `Enemy`, 루트 레이어 `Enemy`). 씬에 미리 놓인 적은 없음 (`Monster_Ex` 캡슐 5개는 삭제) |
| `UI` (꺼짐) | UIDocument → `Sample.uxml` + `Settings.asset`(PanelSettings, 기준 해상도 1200 × 800) |
| `Canvas` | 임시 UGUI(Screen Space Overlay, CanvasScaler 기준 800 × 600) + `UI_Pair`(`playerDice` = `Player` 연결). 자식 `Text (TMP)` 3개 = `Pair_1~3`에 지금 짝을 글자로 보여 줌. 램프 UI를 만들 때 정리 |
| `EventSystem` | UGUI용 이벤트 시스템 (`Canvas`와 같이 생김) |
| `Sound/Global Volume` | URP Volume (`SampleSceneProfile`) |

## 2-3. 에셋 · 설정

| 에셋 · 설정 | 내용 |
|---|---|
| `Assets/Art/Shader/AimFan.shader` | `DiceHammer/AimFan`. URP 반투명(Transparent, ZWrite Off). Quad 위에 UV 극좌표로 부채꼴을 그림 (`_Color` · `_Angle` · `_FillAlpha` · `_EdgeAlpha` · `_EdgeWidth` · `_Softness`). 셰이더 기본색은 노란색 |
| `Assets/Art/Material/` | `Mat_AimFan` · `Mat_Dice` · `Mat_Plane`(꺼진 `Room`만 씀) + 아레나용 URP Lit 4개(12-10, Synty 텍스처를 씀): `Mat_ArenaFelt`(`Carpet_06`에 초록색을 곱함, 텍스처 2m 반복) · `Mat_CasinoCarpet`(`Carpet_01` 주사위 · 카드 · 칩 무늬, 20번 반복) · `Mat_RailWood`(`Wood_01`) · `Mat_RailPad`(짙은 빨강 가죽, 단색). `Mat_Player` · `Mat_Hammer*` 3개는 모델로 바꾸면서 삭제(12-10). `Mat_AimFan`은 셰이더 기본값(노란색, 채움 알파 0.25, 테두리 0.9 · 폭 0.035)으로 되돌림. `Mat_Dice`(십자 받침)는 초록 → 어두운 회색(0.12 · 0.12 · 0.14), 십자 숫자는 흰색. `Mat_Plane`(바닥)은 `Tex_FloorChecker` 타일링 20 → 1m 칸 체커(12-09, 움직임 · 카메라 이동이 보이게) |
| `Assets/Art/Texture/` | `Tex_FloorChecker.png` (256px, 회청색 2톤 2 × 2 체커 + 얇은 테두리. 이방성 8). 임시 바닥용(`Mat_Plane`), 아레나로 바꾼 뒤엔 꺼진 `Room`만 씀 |
| `Assets/Art/Mesh/` | `Mesh_ArenaFloor.asset`(12-10, 코드로 만든 팔각형 바닥 메시. 꼭짓점 9개, 변의 중심까지 12m, UV = 월드 x · z ÷ 2) |
| `Assets/Art/UI/` | `Sample.uxml`(색 상자 4개 시험) · `Settings.asset`(PanelSettings) |
| `Assets/UI Toolkit/UnityThemes/UnityDefaultRuntimeTheme.tss` | 런타임 테마. 기본 폰트를 NotoSansKR로 지정 |
| `Assets/Fonts/` | `NotoSansKR-Regular.otf` + `NotoSansKR-Regular SDF.asset`(동적 아틀라스). TMP 기본 폰트로 지정됨 |
| `Assets/TextMesh Pro/` | TMP Essential Resources |
| `Assets/Synty/` | **다시 임포트(12-10)**. Synty PolygonCasino(251MB) · PolygonGeneric(156MB). Synty 임포트 도우미 `SyntyPackageHelper`(에디터 스크립트)도 같이 들어옴. 12-09에 `Assets/Art/Synty/`를 지웠다가(5-1 에셋 적용 방식) 12-10에 기본 경로로 다시 넣음. 셰이더(`Synty/Generic_Basic` · `Casino_Neon`)는 URP에서 그대로 보임. 캐릭터는 휴머노이드 · T자 자세이고 **애니메이션이 없음**, 망치 무기도 없음(도끼 · 곡괭이 · 삽뿐). **원본은 고치지 않고** `Assets/Art/Prefab/`에 변형 프리팹을 만들어 씀. **저장소에는 안 올림**(`.gitignore`, PC마다 임포트 → 6-1) |
| `Assets/Art/Prefab/` | `Hammer.prefab`(12-10 Synty 소품으로 다시 조립: `Handle` = 당구 큐 `SM_Prop_PoolCue_01`(배율 2.2 · 0.64 · 2.2) · `Head` = 금괴 `SM_Prop_GoldBar_01`(배율 2 · 5 · 1.8) · `Dice` = 주사위 `SM_Item_Dice_01`(배율 9)가 머리 **+Z 면**에 박힘. 루트 = 손잡이 쥐는 자리이자 스윙 회전 중심, 해머는 +Y로 섬, 스윙은 로컬 X축 회전이라 **+Z 면이 내려찍는 앞면**(12-10, 옆면 +X로 찍던 것 고침). 콜라이더 없음. 루트에 Animator(`AC_Hammer`, 루트 모션 끔)) · `PlayerModel.prefab`(12-10, `SM_Chr_Player_Male_01`의 변형 프리팹: 하와이안 셔츠 도박꾼. 팔 뼈만 돌려 팔을 내리고 오른팔은 앞으로 조금 들어 해머 쥐는 자세) · `ChipGuardModel.prefab`(12-10, `SM_Chr_Security_Guard_Male_01`의 변형 프리팹: 초록 제복 경비원. 같은 자세 + 오른손 뼈에 곤봉 `Baton`(당구 큐를 짧고 굵게)) · `Monster.prefab`(적: 캡슐 메시 삭제, 자식 `Model` = `ChipGuardModel`(위치 (0, −1, 0)), CharacterController 계단 높이 0. `Enemy`가 이동 방향으로 돌려서 모델이 플레이어를 봄). 캐릭터는 애니메이션이 없어서 **멈춘 자세로 미끄러지듯 움직임** |
| `Assets/Art/Animation/` | 해머 애니메이션(12-10, Unity CLI로 만듦). `Anim_HammerSwing`(0.3초, 반복 없음, 루트 회전 오일러 키 4개 · 직선 보간: 0초 쉼 (20°, 0°, −10°) → 0.1초 젖힘 (−40°, 0°, −10°) → 0.15초 내려찍음 (120°, −35°, 0°, 몸 안쪽으로 틀어 정면 가운데) → 0.3초 쉼) · `Anim_HammerIdle`(쉬는 자세 키 1개) · `AC_Hammer.controller`(`Idle` 기본 → `Swing`은 코드가 `Play`, 끝나면 바로 `Idle`로 전환). **전체 길이는 코드가 맞춤**(12-11, `PlayerSwing`이 재생 속도 = 0.3 / `SwingDuration`). 단계 비율(젖힘 1/3 · 내려찍음 1/2)은 키 그대로라, 선딜 · 판정 · 후딜 비율을 바꾸면 키를 옮겨야 함 |
| `InputSystem_Actions` | `Player` 맵은 3개만: `Move`(WASD 2D 합성 · 게임패드 왼쪽 스틱), `Roll`(방향키 2D Vector 합성, Value 타입), `Dash`(`Space` · 게임패드 `RB`, 12-11). 템플릿 기본 액션 `Look` · `Attack` · `Interact` · `Crouch` · `Jump` · `Previous` · `Next`와 `Move`의 XR · 조이스틱 바인딩은 삭제(12-10 `9fa8193` · 12-11). `UI` 맵은 템플릿 그대로 |
| URP 렌더러 (`PC_Renderer`) | Renderer Feature는 SSAO 하나뿐. Render Objects 없음 |
| 레이어 · 태그 | 레이어 6 `Enemy` 추가(12-11): `Monster.prefab` 루트(CharacterController)에만 붙임(모델 자식은 `Default`), 대시 통과(`PlayerController.dashPassLayers`)에 씀. 나머지는 기본값. 태그 `Pool` 추가(12-10), `Enemy_Pool`에 붙어 있음. 이 태그를 읽는 코드는 없음 (`EnemyPool`은 태그 대신 `player` 칸으로 플레이어를 받음. 지울지는 3-1 #17) |
| 패키지 | URP 17.3 · Shader Graph 17.3(Synty 셰이더가 씀) · Input System 1.19 · uGUI 2.0(TMP 포함) · ProBuilder 6.0.9 · Timeline · HierarchyDecorator(GitHub) · Unity Pipeline 1.0.1(Unity CLI가 열린 에디터를 조작할 때 씀) · IDE 연동(Rider 3.0 · Visual Studio 2.0). Test Framework 1.6은 Unity Pipeline · Visual Studio 패키지가 필요로 해서 설치는 되어 있음(직접 쓰지 않음). 2026-12-09에 Entities · Entities Graphics · Unity Physics · Unity Version Control(collab-proxy) · Multiplayer Center · Visual Scripting · AI Navigation 제거 |

## 2-4. 구현 방향 (정해짐 · 대부분 아직 프로젝트에 반영 안 됨)

아래는 앞으로 이렇게 만들기로 정한 방향입니다. "지금" 칸이 반영 상태입니다.

| 항목 | 방향 | 이유 | 지금 |
|---|---|---|---|
| 발밑 십자 전개도 `CrossNetView` | **월드 공간 오브젝트** (Quad/SpriteRenderer + TextMeshPro 3D) + Render Objects로 그리는 순서 제어. URP Decal · UI Toolkit · Canvas는 쓰지 않음 (2026-12-08 확정, 기획서 3-3 반영) | 십자를 캐릭터보다 나중에 그리고, 캐릭터 실루엣을 겹쳐 그리는 순서를 정해야 함 (3-3) | `DiceUI` + `CrossNetView`(숫자 표시, 칸 0.8m). 그리는 순서 제어는 없음 |
| 그리는 순서 | URP Renderer에 **Render Objects** 3개: ① `CrossNet` 레이어(깊이 테스트 Always) → ② `Player` 실루엣 → ③ `Telegraph`(적 공격 예고) | 3-3, 3-7 | Render Objects · 레이어 없음 |
| 십자 회전 | 플레이어와 같이 돌지 않고 고정, 위치만 따라감. 카메라 방위가 0°라 십자도 회전 0 | 방향키가 화면 기준이라 `↑` = 화면 위 칸 = +Z (3-1) | ✅ 반영됨 (12-10 방위 0°로 바꾸면서 회전 코드 삭제) |
| 공격 범위 부채꼴 | Quad 1장 + 셰이더(극좌표). 바닥 + 0.02m, Transparent, ZWrite Off | 각도 · 사거리 조절이 쉽고, 대시 쿨다운 링 · 차지 링에 재사용 가능 (3-12) | ✅ 반영됨 |
| 화면 고정 HUD | **UI Toolkit** (램프 · 체력 · 게이지 · 면 정보 패널 · 화면 밖 표시 · 각인소 · 결과 · 설정). Canvas(UGUI)는 되도록 쓰지 않음 | 3-12 | 시험용 UXML(꺼짐)만 있음. 짝 확인용 임시 UGUI `Canvas` + `UI_Pair`가 켜져 있음 (3-1 #20) |
| 수치 위치 | 코드에 박지 않고 SO에서 읽음. **기획서대로 `PlayerConfig` · `SwingConfig` · `FaceData` ×6 등으로 나눔** (`PlayerStat`은 `PlayerConfig`로 대체) | 각인으로 수치가 바뀜 (4-7, 5) | `PlayerConfig` · `SwingConfig` ✅. `FaceData` ×6은 면 효과 작업 때 |
| 적 클래스 | `Enemy` 기본 클래스 + 적 4종이 상속 | 공통 상태 머신 · 피격 처리 공유 (3-7) | `Enemy.cs` 이동만 (CharacterController) |
| 오브젝트 풀 | **종류별 풀** (`EnemyPool`부터. 이펙트 · 칩 풀은 필요할 때 따로) | 웨이브 스폰 · 이펙트 재사용, GC 멈칫 방지 | `EnemyPool` Get/Return ✅ |
| 폴더 구조 | 지금 구조 유지 (`Scripts/{Player, Monster, Camera, UI, SO}`, `Assets/Art/{Material, Shader, Texture, Mesh, Prefab, Animation, UI}`) | 기획서 5를 이 구조로 고침 | ✅ |

---

# 3. 기획서와 다른 곳 · 고칠 곳

## 3-1. 남은 것

| # | 지금 | 기획서 | 할 일 |
|---|---|---|---|
| 7 | `FaceData` ×6 없음 | 면마다 피해 · 효과 수치 (4-2, 5) | 면 효과 작업 때 |
| 15 | 중력 없음 (Y 이동 없음) | — | 아레나가 평면이면 그대로 둬도 됨. 높이 차이가 생기면 추가 |
| 16 | `Tab` · `Esc` 액션 없음 (템플릿 액션 · XR · 조이스틱 바인딩은 12-11에 지움, `Sprint` → `Dash`(`Space`)). 게임패드 왼쪽 스틱은 아날로그라 **이동 방향**은 8방향이 아님(`Facing`은 `SnapTo8Directions`로 게임패드도 8방향). 그래서 스틱으로 움직이면 이동 방향과 `Facing`이 최대 22.5° 어긋남 | `Space` = 대시, `Shift` + 방향키 = 차지, `Tab` 면 정보, `Esc` 일시정지 (3-1) | 대시 · 차지 작업 때 `Dash` · `Charge`로 바꾸고 나머지 삭제 (12-09 결정). 게임패드는 여유 범위 |
| 17 | 태그 `Pool`을 읽는 코드가 없음 (`EnemyPool`이 `player` 칸을 씀) | — | 지울지 미정. 웨이브가 풀을 찾을 때 쓸 수도 있음 |
| 18 | 스윙 결과(맞은 적 수 · 조합 · 잭팟)가 `Debug.Log`로만 나옴 | 피해 · 면 효과 · 조합 효과 · 램프 UI (3-4, 3-5) | 피해 · 램프 UI 작업 때 로그를 지움 |
| 19 | 방향키로 스윙하는 경로(입력 → 버퍼 → 쿨다운)는 12-11에 Input System 키보드 이벤트를 넣어 확인함(↑ 즉시 스윙 · 쿨다운 끝 0.15초 전에 누른 →는 쿨다운 끝 프레임에 나감 · 0.5초 전에 누른 ↓는 버림, 십자 숫자 맞음, 6절 방법). 실제 키보드로 누르는 손맛만 남음 | — | 에디터에서 직접 눌러 손맛 확인 |
| 20 | 화면 HUD가 임시 UGUI `Canvas` + `UI_Pair`(짝 글자 3줄) | 화면 HUD는 UI Toolkit, Canvas는 되도록 안 씀 (2-4, 3-12) | 13 램프 3칸 UI를 만들 때 UI Toolkit으로 옮길지 UGUI로 갈지 정함 |

## 3-2. 해결됨 (2026-12-08 `b8df92f` · 12-09 · 12-10)

> 확인한 것: 배치 모드 컴파일 오류 없음, `DiceTests` 4개 통과(→ 12-09 테스트 삭제. 지금은 컴파일 오류 0만 확인). 표의 "(→ …)"는 해결한 뒤 다시 바뀐 것. 12-11에 확인: 에디터로 씬 · 프리팹 컴포넌트 연결(빈 칸 · 끊긴 칸 0), 플레이 모드에서 키보드 이벤트로 방향키 굴림 · 십자 숫자 · 스윙 버퍼(7절 12-11 검수 줄). 남은 것: 실제 키보드 손맛, 십자 크기 · 부채꼴 색을 눈으로 보기.

| # | 내용 | 바꾼 것 |
|---|---|---|
| 1 | 시작 주사위가 `new(1, 2, 3)`이었음 | `Dice.Start = new(1, 3, 5)` 추가, `PlayerDice`가 여기서 시작 |
| 5 | 적 기본 클래스가 `Monster` | `Monster.cs` → `Enemy.cs` (`.meta` GUID 유지라 씬 캡슐 5개 연결 그대로) (→ 12-09 캡슐 5개 삭제, 지금은 `Monster.prefab`에 붙어 있음) |
| 6 | `PlayerDice`가 TMP 텍스트를 직접 갱신, 첫 굴림 전 `C·U·R·D·L` 글자 표시 | `CrossNetView` 추가(`OnRolled` 구독, 켜질 때 시작 면 표시), 씬 `DiceUI`에 붙이고 TMP 5개 연결 |
| 7 | `PlayerStat` 하나 (체력 300/500 · 속도 10 · 쿨다운 1) | `PlayerConfig` · `SwingConfig` (기획서 값). `PlayerStat.cs/.asset`은 `PlayerConfig`로 이름 변경(GUID 유지). 이동 속도 10 → 6, 굴림 간격 1초 → 0.32초 (→ 12-09 굴림 간격은 쿨다운 `swingCooldown` 1초로 분리, 0.32초는 스윙 중 감속 시간) |
| 10 | 단위 테스트 없음 | `DiceHammer.asmdef` + `Tests/EditMode` 테스트 4개 (→ 12-09 테스트 삭제, asmdef는 유지) |
| 12 | 십자 칸 1.5m, 전체 약 4.7m | `DiceUI` 배율 0.533 → 칸 0.8m, 가운데 칸을 발밑 정중앙으로 |
| 11 | `Roll`이 2D Vector 합성(Value)이라 방향키를 누른 채 다른 방향키를 누르면 굴림이 안 됨, 동시 입력 시 대각선 값 | `Roll` 하나는 유지하고 바인딩 키를 하나씩 읽음. 나중에 누른 키가 버퍼를 덮어써서 우선 (12-09) |
| 13 | `Mat_AimFan` 파란색, 채움 알파 0.78 | 셰이더 기본값(노란색 · 0.25)으로 |
| 14 | 플레이어 CapsuleCollider 중복, `DiceQuad` 5개 MeshCollider | 6개 모두 제거 |
| — | `AimPreview` 사거리 · 각도가 컴포넌트에 있음 | `SwingConfig.hitRange` · `hitAngle`에서 읽음 |
| 2 | 이동이 월드 축 기준 `(input.x, 0, input.y)` | 입력을 `cameraYaw`만큼 돌려 화면 기준으로, `Facing` 8방향 (12-09) |
| 3 | 원근 카메라, 60° · 방위 0°, 고정 위치 | 정사영 50° · 45° + `CameraFollow`(데드존 추적), 화면 세로 15m (12-09) |
| 4 | 방향키 = 주사위만 굴림 (스윙 없음) | `PlayerSwing`: 방향키 = 그 면으로 즉시 스윙, 선딜 · 판정 · 후딜, 판정 끝에 조합 판정. 방향키 입력 · 버퍼는 `PlayerController.UpdateSwing`, 쿨다운은 `PlayerSwing.CanSwing` (12-10) |

---

# 4. 앞으로 할 작업

기획서 7절에 따라 **2주차 플레이테스트(Go/No-Go)**에서 "십자 읽기 · 공격 방향 · 조합 · 난이도 · 대시"를 확인해야 하고, 이 테스트는 **Unity 빌드로** 합니다. 그래서 그것들을 확인할 수 있는 상태까지를 1단계로 잡습니다. 차지 입력은 차지 스윙과 함께 보류했습니다(4-4).

> ⚠️ **일정 주의:** 1단계는 작업 14개(5개 완료, 5개 진행 중(5 숫자 표시 · 9 판정 · 10 적 이동 · 풀 · 12 대시 · 13 조합), 4개 시작 전, 2026-12-11 기준)이고, **마감은 12/15(화)**, 주말 포함 5일 남았습니다. 밀리면 뒤쪽(조합 램프 UI → 면 효과 일부)부터 2주차 테스트 범위에서 빼고, 기획서 7의 해당 항목은 3주차로 미룹니다. 12/13(일) 첫 빌드 때 진척을 보고 뺄지 정합니다.

### 날짜별 계획 (12-10 다시 짬)

하루 단위로 **"그날 끝나면 테스트할 수 있는 것"**이 생기게 묶었습니다. 앞 날은 뒤 날의 바탕입니다(피해 → 넉백 → 강타 · 보호막).

> **12-11 진척:** 12/10 작업(실제 방향키 확인 · 9 피해 · 10 적 체력 · 피격 · 죽음)은 아직 시작 전입니다. 대신 12/13 작업인 **12 대시**를 먼저 했습니다(무적 제외). 그래서 12/11에는 12/10 작업부터 하고, 12/11 작업(칩 경비원 공격 · 플레이어 체력 · 자동 스폰)은 하루씩 밀리며, 12/13에는 대시 대신 그 몫을 메웁니다.

| 날짜 | 작업 (4-1 번호) | 그날 끝난 기준 |
|---|---|---|
| 12/10 (목) | 실제 방향키 확인(3-1 #19, 직접) · **9 피해** · **10 적 체력 · 피격 · 죽음**(`EnemyPool.Return`) | 칩 경비원(체력 60)이 3~5대에 죽고 풀로 돌아감 |
| 12/11 (금) | **10 칩 경비원 공격**(쫓기 → 예고 0.5초 → 곤봉 10 → 1.5초 간격, 거리 1.2m) · 넉백 · 벽 충돌 + **플레이어 체력 100 · 피격**(최소, 2단계에서 당겨 옴) + **테스트용 자동 스폰**(일정 간격으로 `EnemyPool.Get`, 웨이브 대신) | 적에게 맞아 죽을 수 있음 → 난이도 테스트 가능 |
| 12/12 (토) | **8 자동 조준** + **11 면 효과 ①** `FaceData` ×6 · 1 표식 · 2 연타 · 5 강타(넉백 3m) · 6 폭발 | 면마다 피해 · 효과가 다르게 들어감 |
| 12/13 (일) | **11 면 효과 ②** 3 번개(연쇄) · 4 방패(보호막) + **12 대시** + **첫 빌드** | 빌드에서 한 판이 돌아감. 진척 보고 컷 결정 |
| 12/14 (월) | **5 십자** 면 색 · 면 아이콘 · 금색 칸 테두리 + **13 램프 3칸 UI** + **6 그리기 순서** | 화면만 보고 조합을 낼 수 있음 |
| 12/15 (화) | **15 히트스톱 · 흔들림** 최소 + 버그 수정 · 최종 빌드 → 플레이테스트 | 마감 |

- **여유 되면 (프로토타입 우선):** 가운데 칸 0.15초 튀어오름(5), 부채꼴 진한 금색(9). 면 아이콘은 기획서 7 '면 아이콘' 테스트 항목이라 뺄 수 없음.
- **2주차 테스트에서 빠지는 것:** 칩 더미(헛스윙 셋업은 허공 스윙만 봄), 화면 밖 표시(4주차 Unity), 조합 효과 3종(2단계, 램프만 켜짐).

## 4-1. 1단계: 손맛 확인용 최소 전투 (2주차 플레이테스트 대상)

| 순서 | 작업 | 기획서 | 메모 |
|---|---|---|---|
| 1 | ~~주사위 정리: 시작 면 수정, 단위 테스트~~ | 3-3 | ✅ 2026-12-08 |
| 2 | ~~씬 정리: 콜라이더 제거, `Mat_AimFan` 색 되돌리기~~ | — | ✅ 2026-12-08 |
| 3 | ~~카메라: 정사영 50° · 45°, 데드존 추적 + `DiceUI` 재배치~~ | 3-2 | ✅ 2026-12-09. 12-10에 방위 45° → 0°(5-1). 화면 세로 12m → 15m, 화면 가운데 고정 → 데드존(8 × 4.5m)으로 바꿈(5-1) |
| 4 | ~~화면 기준 이동 + `Facing` 8방향~~ | 3-1, 3-4 | ✅ 2026-12-09 |
| 5 | **`CrossNetView`**: 다섯 칸(받침 · 면 색 · 아이콘 · 숫자 · 금색 칸 테두리), 회전 없이 고정(화면 축 = 월드 축), 가운데 칸 0.15초 튀어오름 | 3-3 | 🟡 숫자 표시 · 칸 0.8m · `OnRolled` 구독 · 어두운 받침 + 흰 숫자(12-09)는 됨. 면 색(12-10 바꿈, 5-1): 1 빨강 · 2 주황 · 3 하늘 · 4 남색 · 5 분홍 · 6 모래, 금색 칸은 테두리만. 금색 칸 계산은 `PairTracker.GetGoldCells` ✅ |
| 6 | Render Objects 순서 설정 (`CrossNet` → `Player` 실루엣 → `Telegraph`) + 레이어 추가 | 3-3, 3-7 | |
| 7 | ~~**`PlayerSwing`**: 방향키 → 그 면으로 스윙, 선딜 0.1 · 판정 0.05 · 후딜 0.15, 스윙 중 이동 30%, 쿨다운 1초 · 입력 버퍼 0.2초, 헛스윙도 굴림~~ | 3-1, 3-4, 4-1 | ✅ 2026-12-10. 방향키 입력 · 버퍼는 `PlayerController.UpdateSwing`, 스윙 동작은 `PlayerSwing`(쿨다운 `CanSwing`), 스윙 시작 때 `PlayerDice.Roll`, 판정 끝에 `TryBreak`, 해머 젖힘 → 내려찍기. 실제 방향키 입력은 확인 못 함(3-1 #19) |
| 8 | `Enemy` 레이어 + **자동 조준** (`AimAssist` 순수 함수: ±70°, 사거리 안 적 우선 · 없으면 사거리 + 0.8m) | 3-4, 4-1 | 🟡 `Enemy` 레이어 ✅(12-11, 대시 통과 때 먼저 만듦). 남은 것: 자동 조준. `AimPreview`와 `PlayerSwing`이 같은 함수를 씀 |
| 9 | 부채꼴 판정(90°, 2.2m) + 피해 + 부채꼴 진한 금색 | 3-4 | 🟡 판정 ✅(12-10 적 중심 → 12-11 적 몸이 걸치면 맞음, 5-1). 남은 것: 피해, 부채꼴 진한 금색(`MaterialPropertyBlock`으로 `_Color` 변경. "범위 안에 적이 있는지"는 `PlayerSwing` 판정과 같은 함수로 봐야 표시와 판정이 맞음) |
| 10 | 적 1종 **칩 경비원** `ChipGuard : Enemy` (걸어와서 곤봉, 예고 0.5초) + `Enemy` 기본 클래스(상태 머신) | 3-7, 4-3 | 🟡 `Enemy` 이동(**CharacterController**로 플레이어를 쫓음, 5-1) · `EnemyPool` Get/Return ✅ (2026-12-09, 원래 2단계였던 풀을 먼저 함). 남은 것: 체력 · 피격 · 죽으면 `EnemyPool.Return`, 상태 머신, 곤봉 공격 · 예고, 넉백 · 벽 충돌(같은 `Move`) |
| 11 | **면 효과 6종** `FaceEffectRunner` + `FaceData` ×6 | 3-4, 4-2 | 수치는 4-2 (12-10 줄인 안: 피해만 20 · 여러 명 15 · 보조 12~15, 스윙은 모두 0.3초) |
| 12 | 대시 (`Space`, 3.5m · 0.2초 · 무적 0.15초 · 쿨다운 0.8초) | 3-2 | 🟡 2026-12-11. `PlayerController.UpdateDash`: `Space` 누른 순간, 이동 입력 방향(없으면 `Facing`)으로 0.2초에 3.5m, 쿨다운 0.8초, 레일에 막힘, 적은 통과(끝날 때 겹치면 밀려남, 12-11), 스윙 중에는 안 나감, 대시 중 방향키는 대시 끝까지 버퍼. 입력 액션 정리(3-1 #16) ✅. 남은 것: 무적 0.15초(체력 작업 때), 후딜을 대시로 끊기(4-4 보류) |
| 13 | **조합** `PairTracker` (무작위 짝) + 금색 칸 + 위쪽 램프 3칸(UI Toolkit) | 3-5 | 🟡 `PairTracker` 로직 · 금색 칸 계산 · `PairConfig.asset` ✅, `PlayerDice`가 보관 · `PlayerSwing`이 판정 끝에 `TryBreak` ✅ (12-10). 무작위 짝 · 잭팟 때 다시 뽑기 ✅ (12-10), 짝 숫자는 임시로 `UI_Pair`가 표시. 남은 것: `CrossNetView` 금색 칸 테두리, `PairLampView` |
| 15 | 히트스톱 · 화면 흔들림 `HitFeel` 최소 버전 | 3-13 | 손맛 판단에 필요 |

## 4-2. 2단계: 한 판 구성

- 적 3종 추가: 카드 방패병 · 룰렛 굴리개 · 주사위 머리 경호원 + 금테 엘리트 (3-7)
- 웨이브 `WaveManager` · `WaveData` ×7, 스폰 예고, 칩 더미 (3-2, 4-4). 스폰 지점 8곳에서 `EnemyPool.Get`으로 꺼냄(테스트 키 O/P와 1단계의 테스트용 자동 스폰 삭제). 이펙트 · 칩 풀은 필요할 때 따로 만듦
- 아레나 '세븐스 핏' 스폰 지점 8곳 (3-2). 바닥 · 레일 · 장식은 12-10에 만듦(2-2 `Env/Arena`)
- 조합 효과 3종 `PairEffectRunner`, 잭팟 연출 · 8초 정산 표시 (3-5)
- 관중 환호 게이지 (3-6). 환호 스윙은 차지와 같은 입력이라 차지와 함께 보류(4-4)
- 체력 · 피격 · 보호막, 왼쪽 아래 HUD (3-2, 3-12). 체력 · 피격 최소 버전과 보호막(4 방패)은 1단계에서 먼저 함(12/11 · 12/13)
- 화면 밖 적 표시 `OffscreenIndicator` (3-2)

## 4-3. 3단계: 보스 · 메타 · 화면

- 보스 딜러 (사이클 · 약점 · 패턴 3개 · 2페이즈) (3-8, 4-5)
- 각인소 · 각인 9종 · 칩 경제 (3-9, 4-6, 4-7) ← `Engrave` 구조로 새로 만듦 (빈 `Relic.cs`는 2026-12-09에 삭제)
- 점수 · 결과 화면 · 도장 · 저장 `SaveData` (3-10, 5)
- 타이틀 · 일시정지 · 설정 · 면 정보 패널(`Tab`) · 첫 판 조작 안내 (3-11, 3-12)

## 4-4. 보류 · 컷라인 (기획서 6)

**프로토타입 뒤로 보류 (12-10 결정):** 2주차 플레이테스트에 꼭 필요한 최소만 먼저 만듭니다.

| 보류한 것 | 지금 | 다시 넣을 때 |
|---|---|---|
| 차지 스윙 (`Shift` + 방향키 0.6초, 무작위 면 ×2, 십자 섞기) · 환호 스윙 | `Dice.ShuffleTo`만 있음(쓰는 곳 없음) | 입력 액션 `Charge`, 무작위 선택, 피해 배율 |
| 면마다 다른 스윙 시간 (0.25 ~ 0.55초) | 모든 면 0.3초 (`SwingConfig` 한 벌). 면 밸런스는 피해 · 효과로만 맞춤(12-10) | `FaceData`에 스윙 시간 필드 추가, 면 피해도 다시 맞춤 |
| 후딜을 대시로 끊기 (12-11) | 스윙 중(0.3초)에는 대시가 안 나감 | `PlayerSwing`에 "판정 끝남"을 알려 주는 프로퍼티를 두고, 대시 조건을 `IsSwinging` 대신 그것으로 |
| 면 효과 세부 규칙 (2 연타 경직 · 4 헛스윙 보호막 · 보호막 겹 쌓기) | 기획서 3-4 줄인 안(12-10): 보호막 1겹 · 덮어쓰기, 적중했을 때만 효과 | 헛스윙 보호막은 룰렛 굴리개를 만들 때(3주차), 나머지는 2주차 테스트 결과를 보고 |
| 은색 칸 · 조합 효과 5종 (기획서 컷라인 항목을 먼저 적용) | 효과 3종(램프 칸에 고정), 금색 칸만. 새 조합 추첨은 12-10에 무작위 짝으로 다시 넣음 | 기획서 6 '여유 되면' |

**컷라인 (일정이 밀리면 이 순서로 뺌):** 보스 2페이즈 → 조합 각인 3종 → 첫 판 안내를 안내판 텍스트로 → 금테 엘리트

---

# 5. 정해야 할 것

## 5-1. 결정 사항 (2026-12-08 ~ 12-10)

| 질문 | 결정 | 반영 |
|---|---|---|
| 2주차 플레이테스트 방식 | **Unity 빌드** | 4절 1단계 범위 그대로, 일정 주의 추가 |
| 주사위 코드 이름 | **지금 코드 기준** (`Dice` · `DiceFaces` · `PlayerDice` · `Vector2Int` 방향) | 기획서 용어표 · 3-3 코드 · 5절 수정 (`JudgeDie` · `RollDirection` 삭제) |
| 적 클래스 구조 | **`Enemy` 기본 클래스 + 적 4종 상속** | 기획서 용어표 · 5절 수정 (`EnemyBase` → `Enemy`) |
| 오브젝트 풀 (12-09 수정) | **종류별 풀, `EnemyPool`부터** (처음 결정한 공용 `PoolManager`는 취소) | 적 풀이 먼저 필요해서 적 전용으로 시작. 이펙트 · 칩 풀은 필요할 때 따로. 기획서 용어표 · 5절 수정 |
| 폴더 구조 | **지금 구조 유지** | 기획서 5절 폴더 트리를 지금 구조로 수정 |
| 스탯 SO | **기획서대로 분리** (`PlayerConfig` · `SwingConfig` · `FaceData` ×6 …) | 3-#7, 4절 7번 |
| 발밑 십자 그리는 방식 | **월드 공간 오브젝트 + Render Objects** | 기획서 3-3 · 5절 수정 ("데칼" 표현 삭제) |
| `Mat_AimFan` 파란색 | **시험용. 노란색으로 되돌림** | 3-#13, 4절 2번 |
| 방향키 입력 방식 (12-09 → 12-09 수정) | **`Roll` 액션 하나 유지** (2D 합성 바인딩), 코드에서 바인딩 키를 하나씩 읽음 (`wasPressedThisFrame` + 부분 이름 up · down · left · right) | 액션은 바인딩에 묶어 두고(12-08 되돌림), 누른 채 다른 방향키 누르기 · 나중에 누른 키 우선(3-1) · 입력 버퍼를 처리. 처음 결정한 버튼 액션 4개는 취소. 게임패드 `ABXY`도 같은 액션에 합성 바인딩으로 추가하면 됨 |
| `PairTracker` 보관 위치 (12-09) | **`PlayerDice`** (`PairConfig`를 받아 만들고 보관) | 새 매니저 없이 주사위와 조합 기록을 한 곳에. `CrossNetView` · 램프 UI는 `PlayerDice`만 봄. 4절 13번, 기획서 5절 |
| 적 이동 방식 (12-09) | **CharacterController** (플레이어를 직접 쫓음, NavMesh 안 씀) | 평평한 팔각형 아레나라 길 찾기가 거의 필요 없고, 넉백 · 벽꽝 충돌을 같은 `Move`로 처리. 4절 10번, 기획서 5절. 그래서 AI Navigation 패키지도 제거. 12-09 Rigidbody로 시험했다가 이 결정대로 `Enemy` · `Monster.prefab`을 CharacterController로 되돌림 |
| Synty 에셋 저장소 관리 (12-09, 12-10 확인) | **`.gitignore`로 빼고 PC마다 임포트** (12-10: 지금 경로 `Assets/Synty/`도 추가) | 유료 에셋은 재배포 금지라 GitHub에 올리지 않음. 임포트한 커밋을 Synty 없이 다시 만들어(`37c3a21`) 히스토리에서도 뺌. 12-10 저장소를 비공개로 바꿨지만, 나중에 포트폴리오로 공개할 때 히스토리를 다시 쓰지 않으려고 계속 뺌. 다른 PC 작업 방법은 6-1 |
| 작업 순서 (12-09) | **적 이동 · 풀을 마무리하고 1단계(카메라 → 스윙 → 판정)로** | 4절 1단계 |
| 카메라 추적 방식 (12-09) | **데드존**: 화면 가운데 바닥 기준 8m × 4.5m 상자 안에서는 카메라가 가만히, 밖으로 나간 만큼만 따라감. 에디터에서 상자를 초록 기즈모로 표시 | 플레이어를 화면 정중앙에 고정하지 않음. 기획서 3-2 · 4-1 표 · 5절 수정 |
| 카메라 화면 크기 (12-09) | **화면 세로 15m**(`viewHeight`, 설정 '보통')를 기본으로. 12m는 '가깝게' 설정으로 남김 | 맵이 다 보이지는 않아도 어느 정도 보이게. 십자 칸이 720p에서 약 48px → 38px로 작아짐 → 2주차 "십자 읽기"에서 확인(5-3) |
| 에셋 적용 방식 (12-09) | **에셋스토어 에셋은 모두 지우고, 프로토타입은 기본 오브젝트로** (→ 12-10 바꿈: Synty 다시 씀, 아래 "에셋 적용 방식 다시") (캡슐 · 큐브 · Plane · Quad · ProBuilder + 단색 머티리얼) | 기능 · 손맛을 먼저 확정하고 아트 에셋은 나중에 적용. 지금 프로젝트의 에셋스토어 에셋은 Synty뿐이었음(삭제). 나중에 다시 넣을 때는 6-1의 저장소 규칙을 따름 |
| 프로토타입 범위 (12-10) | **디테일한 기능 · 연출은 보류**, 플레이테스트에 꼭 필요한 최소만. 이미 만든 것도 같은 기준으로 정리 | 보류: 차지 스윙 · 면별 스윙 시간. 정리: 은색 칸 · `IsSevenSum` · `AimPreviewCreator` 삭제. 남김: 자동 조준 · 부채꼴 진한 금색 · 십자 표시 · 히트스톱 등. 4-4 |
| 조합 짝 (12-10) | **합 7 짝 3개 고정** (새 조합 추첨 · 효과 5종 삭제) (→ 12-10 바꿈: 아래 "조합 짝 무작위") | 은색 칸을 지우면 합 7이 아닌 짝을 안내할 수 없어서 기획서 컷라인 항목을 먼저 적용. 기획서 1 · 3-3 · 3-5 · 4 · 5 · 6 · 7 수정 |
| 조합 짝 다시 검토 (12-10) | **합 7 유지.** (→ 12-10 바꿈: 아래 "조합 짝 무작위") 같은 방향 연타만으로 램프 2개가 켜지고, 축을 한 번 바꾸면 잭팟(약 7타)이 나는 것을 알고 유지 | 합 7 짝 = "같은 방향 두 번"이라 합 7을 둔 채로는 연타를 막을 수 없음. 플레이테스트에서 너무 쉬우면 1순위 대안은 **합 7 짝을 뺀 랜덤 짝**(6면을 3짝으로 나누는 8가지 중 추첨, 판 시작 · 잭팟마다. 램프에 짝 숫자 표시 필수) |
| 조합 짝 무작위 (12-10) | **완전 무작위 짝**: 판 시작 · 잭팟 때 6면을 2개씩 나누는 15가지 중 하나를 뽑음(직전과 같은 나눔만 제외, 합 7 짝도 나옴). 효과는 램프 칸에 고정(① 연쇄 폭발 · ② 벽꽝 · ③ 감전 보호막) | 합 7 고정이면 같은 방향 연타만으로 조합이 계속 남. 후보 비교(합 7 아닌 고정 짝 · 합 7 뺀 랜덤 8가지 · 완전 랜덤 15가지 · 3타 패턴)에서 판마다 운이 섞이는 완전 랜덤을 고름. 약 47%의 판에 합 7 짝이 1개 이상 걸려 그 칸은 연타로 켜짐(합 7 짝 3개가 다 걸리는 판은 1/15), 나머지 짝은 옆으로 꺾어 쳐야 남. 램프 · 화면에 짝 숫자 표시 필수. 기획서 1 · 3-5 · 4 · 5 · 6 · 7, 그림 `03_roll_sequence` 수정 |
| 스윙 판정 기준 (12-10) | **적 중심**이 부채꼴 안이면 맞음 (→ 12-11 바꿈: 아래 "붙은 적 판정") | 바닥에 그린 부채꼴과 판정 범위를 같게 |
| 해머 내려찍기 (12-10) | **몸 안쪽으로 틀어 정면 가운데에** 내려찍음 (`Anim_HammerSwing` 0.15초 키 (120°, −35°, 0°)) | 오른손에서 그냥 내리면 부채꼴 오른쪽 끝에 떨어짐 |
| 에셋 적용 방식 다시 (12-10) | **Synty 에셋을 다시 씀** (12-09 결정을 바꿈). 플레이어 · 적 · 해머 · 아레나를 Synty로, 원본은 고치지 않고 변형 프리팹 · 새 재질로 | 저장소를 비공개로 바꾸고 Synty를 다시 임포트함. 기본 도형만으로는 플레이테스트에서 무엇이 무엇인지 알아보기 어려움 |
| 캐릭터 · 해머 고르기 (12-10) | 플레이어 **`SM_Chr_Player_Male_01`**(하와이안 셔츠 도박꾼) · 칩 경비원 **`SM_Chr_Security_Guard_Male_01`**(초록 제복 + 곤봉) · 해머 **금괴 머리 + 당구 큐 손잡이 + 앞면 주사위** · 아레나 꾸미기 **관중 + 소품 + 네온** | 후보 캡처(플레이어 4 · 경비원 3 · 해머 2 · 아레나 범위 3)에서 고름. 플레이어(빨강 · 흰색)와 경비원(초록)이 초록 펠트 위에서 구별되게. 캐릭터 애니메이션은 Synty에 없어서 팔 자세만 고친 멈춘 자세(걷기 · 휘두르기 몸 동작은 프로토타입 뒤로) |
| 캐릭터 계단 높이 (12-10) | 플레이어 · 적 CharacterController **`stepOffset` 0**, 바닥 콜라이더 없음 | 중력이 없어서 레일을 계속 밀면 계단 오르기로 조금씩 떠오르고(400프레임에 0.25m), 바닥 콜라이더에 닿으면 0.08m 뜸. 둘 다 없애면 높이 1.0 그대로 |
| 컴포넌트 연결 규칙 (12-10) | 같은 오브젝트의 컴포넌트는 `Awake`에서 `GetComponent`, 다른 오브젝트 · SO는 `[SerializeField] private` 칸, `public` 프로퍼티는 다른 스크립트가 읽을 때만. SO는 쓰는 스크립트마다 자기 칸으로 받음 | `AimPreview` · `CrossNetView`가 `PlayerController`를 거치지 않고 SO를 직접 받음, `EnemyPool`은 태그 대신 `player` 칸 |
| 주석 · 수치 규칙 (12-10) | 주석은 핵심 한 줄 + 짧은 부가 설명, "(기획서 3-3)" 같은 절 번호는 쓰지 않음. 밸런스 수치는 소수점 1자리, 2자리면 끝자리 0 · 5 | 스윙 0.32 → 0.3(0.1 · 0.05 · 0.15) 등 기획서 수치 18곳 수정 |
| 십자 면 색 (12-10) | **면마다 다른 색**: 1 빨강 · 2 주황 · 3 하늘 · 4 남색 · 5 분홍 · 6 모래 (초록 · 금색 · 노랑은 안 씀). 기획서 `FaceData.pairColor` → `faceColor` | 짝이 무작위라 '합 7끼리 같은 색 = 짝'이 안 맞음. 색은 면 구분용, 지금 짝은 램프 숫자 · 금색 칸으로 알림 |
| 금색 칸 표시 (12-10) | 금색 테두리 깜빡임만, 글자("7")는 안 띄움 | 무작위 짝은 합이 7이 아닐 수 있음. 프로토타입은 최소로 |
| 이벤트 선언 (12-10) | `PlayerDice.OnRolled` · `PairTracker.OnPairsRolled`는 `event` | 다른 스크립트가 `= null`로 구독을 지우거나 직접 부르지 못하게 |
| 면 · 조합 효과 줄임 (12-10) | **면 효과:** 1 표식 12 + 표식 10초(+20%) · 2 연타 10 × 2 · 3 번개 15 + 4m 안 2명에게 10 · 4 방패 12 + 보호막 1겹 6초 · 5 강타 15 + 넉백 3m · 6 폭발 15(정면 1.6m 반경 2m). **조합 효과(3칸 유지):** ① 연쇄 폭발 = 맞은 적마다 30 · 반경 2m, ② 벽꽝 = 맞은 적 6m 넉백 · 레일 충돌 +30, ③ 감전 보호막 = 보호막 1겹 6초 + 주변 3m 20. 잭팟은 그대로. 보호막은 1겹, 다시 얻으면 덮어씀 | 효과가 많고 예외 규칙이 많아 6일 안에 만들기 무거움. 스윙이 모두 0.3초라 **효과가 붙을수록 피해를 낮춰** 면 사이 밸런스를 맞춤(5 강타 40 → 15). 2 연타 경직 · 4 헛스윙 보호막 · 보호막 겹 · 면별 스윙 시간은 2주차 뒤에 다시 검토 |
| 카메라 방위 0° (12-10) | 카메라 회전 (50°, **0°**, 0): 화면 오른쪽 = 월드 +X, 화면 위 = 월드 +Z. `cameraYaw` · `ScreenToWorld` · `WorldToScreen` · `GetScreenRotation` 삭제, 이동은 `(input.x, 0, input.y)`, 십자 회전 0, 아레나 장식은 −45° 옮김 | 화면 방향과 월드 축을 같게 해서 방향 변환 없이 쉽게 (사용자 요청). 팔각형 바닥 · 레일은 45° 돌려도 같은 모양이라 그대로 |
| 대시 키 (12-11) | **기획서대로 `Space`** (`9fa8193`에서 템플릿 `Sprint`를 바꿔 `Left Shift`였음). 게임패드는 `RB` | `Shift`는 차지(보류) 입력으로 비워 둠. 기획서 1 · 3-1 그대로 |
| 대시 코드 위치 (12-11) | **`PlayerController.UpdateDash`** (기획서 5절의 `PlayerDash` 컴포넌트는 만들지 않음) | 입력 · 이동 · 스윙 버퍼가 한 `Update`에서 순서대로 돌아가야 해서. 기획서 5절 수정 |
| 대시 수치 · 규칙 (12-11) | 기획서 값(3.5m · 0.2초 · 쿨다운 0.8초), 필드 이름도 기획서대로 `dashDistance` · `dashDuration` · `dashCooldown`. 스윙 중에는 대시 안 됨, 대시 중에는 스윙 안 되고 방향키는 버퍼 | 후딜 끊기는 4-4 보류, 무적은 체력 작업 때 |
| 붙은 적 판정 (12-11) | **적 몸이 부채꼴에 걸치면 맞음**: 사거리 2.2m + 적 반경, 각도는 반각 45° + `asin(적 반경 / 거리)` | 적 중심 기준이면 공격 거리 1.2m에 붙은 적 3마리가 서로 밀려 −50.5° · 0° · +50.5°에 서서 가운데 1마리만 맞았음(몸 절반이 부채꼴에 걸쳐 보여도 안 맞음). 기획서 3-4 자동 조준도 '사거리 + 적 반경'을 씀. 판정이 바닥 부채꼴보다 적 반경만큼 넓어짐. 기획서 3-4 · 4-1 수정 |
| 대시 적 통과 (12-11) | **대시 중에는 적을 통과**, 끝날 때 겹쳐 있으면 겹친 만큼 밀려남. 레일은 그대로 막힘 | 방패병 등 뒤 잡기 · 둘러싸였을 때 빠져나가기(기획서 3-2 · 3-7). 처음엔 `CharacterController`끼리 부딪혀 2.5m 앞 적에게 대시하면 1.06m만 갔음. 적 레이어 `Enemy`(4-1 #8 일부)를 이때 만듦. 기획서 3-2 · 4-1 수정 |
| `UI_Pair` 칸 이름 (12-11) | `Pair_1` ~ `Pair_3` → `pair1Text` ~ `pair3Text` + 클래스 설명 주석 | 다른 코드처럼 private 칸은 소문자로 시작. `FormerlySerializedAs`로 씬 연결 유지(씬은 새 이름으로 다시 저장함) |

## 5-2. 열린 질문

| 질문 | 선택지 | 메모 |
|---|---|---|
| 십자 숫자 가독성 | 바닥에 눕힘 / 숫자만 카메라 쪽으로 약간 세움 | 50°로 내려다보면 바닥 숫자가 세로로 약 0.77배 납작해짐. 2주차 "십자 읽기"에서 확인 |
| 뒤에 나올 적 체력 (12-10) | 그 적을 만들 때 체력 낮춤 / 그대로 두고 각인으로 보충 | 면 피해를 낮춰서(평균 약 22 → 15) 방패병 · 굴리개 · 경호원 타격 수가 약 1.5배. 칩 경비원(60)은 3~5타로 괜찮음 |

## 5-3. 플레이테스트에서 확인할 것 (기획서 7에서 지금 작업과 관련된 것)

- 0.5초 안에 십자를 읽고 방향키를 고르는지, 화면 세로 15m에서 칸당 약 38px(720p) 크기가 충분한지 (작으면 12m로)
- 데드존(8m × 4.5m) 크기가 적당한지: 너무 크면 화면 가장자리 적이 늦게 보이고, 너무 작으면 화면이 자주 움직임
- 자동 조준(±70°)이 의도한 적을 치는지
- 부채꼴이 십자를 가리지 않는지 (부채꼴은 십자 아래에 깔림)
- 스윙 0.3초 · 쿨다운 1초가 답답하지 않은지, 해머 젖힘 → 내려찍기가 맞히는 느낌을 주는지
- 면 6개를 고루 쓰는지, 한 면(예: 피해만 2 연타)으로 쏠리지 않는지. 쏠리면 피해 · 효과 수치만 조정
- 무작위 짝을 램프(지금은 `UI_Pair` 글자) · 금색 칸으로 읽고 꺾어 치기로 조합을 내는지. 합 7 짝이 걸린 판(같은 방향 연타로 그 칸 공짜)이 너무 쉬운지, 합 7 짝이 없는 판이 너무 어려운지, 잭팟 뒤 새 짝을 8초 안에 읽는지. 판마다 차이가 너무 크면 합 7 짝을 빼거나 1개까지만 허용(조건 한 줄)

---

# 6. 참고 메모

- **부채꼴 만들기:** 씬의 `Player_Root/Aim`(바닥에 눕힌 Quad + `Mat_AimFan` + `AimPreview`)을 복사해서 씀 (만드는 메뉴 `AimPreviewCreator`는 12-10 삭제). 새로 만들면 MeshRenderer의 그림자 드리기 · 받기를 직접 꺼야 함. 스케일이 있는 오브젝트의 자식으로 두지 않음 (크기가 틀어짐).
- **해머 휘두르기 고치기:** 하이어라키에서 `Player/Body/Hammer`를 고르고 Animation 창(Ctrl+6)에서 `Anim_HammerSwing` 키를 옮기거나 각도를 바꿈. 판정 시간은 코드(`SwingConfig`)가 정함. 클립 전체 길이는 재생 속도로 스윙 전체 시간에 저절로 맞춰지지만(12-11), 젖힘 · 내려찍음 키의 비율(1/3 · 1/2)은 선딜 · 판정 비율과 손으로 맞춰 둠. 쉬는 자세를 바꾸면 `Anim_HammerIdle`과 `Anim_HammerSwing`의 처음 · 끝 키도 같이 바꿈.
- **부채꼴 수치 바꾸기:** 사거리 · 각도는 `Scripts/SO/SwingConfig.asset`의 `hitRange` · `hitAngle`에서 (머티리얼의 `_Angle`은 덮어써짐). 플레이를 시작해야 적용됨(`AimPreview.Start`에서 크기 · 각도를 정함. 편집 중 바로 반영하던 `OnValidate`는 `37c3a21`에서 빠짐). 실제 판정은 이 부채꼴보다 적 반경만큼 넓음(2-1 `PlayerSwing`). 색 · 테두리는 `Mat_AimFan`에서.
- **명령줄로 열린 에디터 조작:** Unity CLI(`unity`, `%LOCALAPPDATA%\Unity\bin\unity.exe`)가 설치되어 있어서 에디터를 조작해 구현 및 검수가 가능하다. `com.unity.pipeline` 패키지로 열린 에디터에 붙는다. `unity status`(연결 확인) → `unity recompile <프로젝트>`(컴파일 오류 확인) → `unity command console get --since <커서> --level error`.
- **명령줄로 플레이 테스트:** 에디터 창이 뒤에 있으면 플레이 모드가 거의 멈춤(20초에 16프레임). `unity command editor.playmode start`로 켜면 플레이 모드 동안 Run In Background가 저절로 켜지고 끝나면 되돌아감(12-11 확인, 빌드 설정은 그대로). 에디터에서 직접 플레이를 켰을 때만 `editor.playmode set_run_in_background --enabled true`가 필요. `runtime simulate_key`는 이동 키는 되지만 키를 떼는 입력이 가끔 빠지고 방향키 굴림은 안 잡힘. **방향키까지 넣으려면(12-11)** `script eval`에서 `InputSystem.settings.editorInputBehaviorInPlayMode`를 `AllDeviceInputAlwaysGoesToGameView`로 잠시 바꾸고 `InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(Key.UpArrow))`로 누르고 `new KeyboardState()`로 뗌(끝나면 설정 되돌림). 시간에 맞춰 누르려면 `EditorApplication.update`에 콜백을 걸고 `Time.time` 기준으로 진행, 결과는 `Debug.Log` → `console get`. 프레임레이트별 확인은 `Time.captureDeltaTime = 1f / fps`(끝나면 0). 플레이 모드를 켠 직후에는 도메인 리로드 중이라 `script eval`이 실패할 수 있으니 `EditorApplication.isPlaying`이 될 때까지 다시 시도. 스윙 판정 · 조합은 `unity command script eval`로 `EnemyPool.Get`으로 적을 앞에 꺼낸 뒤 `PlayerSwing`의 `Swing(방향)`을 리플렉션으로 불러 확인할 수 있음 (Git Bash에서는 `export MSYS_NO_PATHCONV=1`을 먼저 해야 `/Player_Root/Player` 같은 경로가 안 바뀜).
- **카메라 데드존 바꾸기:** `Main Camera`의 `CameraFollow` → `deadZoneWidth` · `deadZoneDepth`(바닥 기준 m). 씬 뷰에 초록 상자로 보임.
- **셰이더 디버그:** `AimFan.shader`의 `frag` 마지막 줄을 `return half4(r, r, r, 1);`처럼 바꾸면 중간값을 색으로 볼 수 있음.
- **TMP 기본 폰트 다시 지정:** 메뉴 Tools → Font → Set NotoSansKR as Default Font.
- **컴파일 오류 확인:** Unity Console 또는 `%LOCALAPPDATA%\Unity\Editor\Editor.log`의 `error CS`.
- **기획서 그림:** `Assets/Doc/DiceHammer_images/`에 4장(`01_core_loop` · `02_crossnet_hud` · `03_roll_sequence` · `04_boss_cycle`). 원본 HTML은 `Assets/Doc/DiceHammer_source~/img/`에 있고(이름 끝 `~` 때문에 Unity는 무시, git만 추적), `Assets/Doc/DiceHammer_source~/render_images.ps1 <이름>`을 실행하면 Edge로 찍어 `DiceHammer_images/`에 바로 저장한다. 여러 장을 한 번에 찍으면 가끔 하나가 빠지므로 한 장씩 찍는다. 2026-12-09에 네 장 모두 지금 용어로 고침(세븐 램프 → 조합 램프, 램프 색 = 역할 색, 금색 칸 = 지금 치면 조합 완성, 세븐 찬스 = 조합 효과 피해 ×2). 원본이 없던 `10_prototype_screen.png` 참조는 기획서에서 뺌.
- **저장소에 없는 문서:** `DiceHammer_1인개발제작기획.md`(일정 · 비용 · 시장 조사)는 저장소 밖 기획 폴더에만 있음.

## 6-1. Synty 에셋 저장소 관리 (2026-12-09, 12-10 정리)

Synty(PolygonCasino · PolygonGeneric)는 유료 에셋이라, 게임 빌드에 넣어 쓰는 건 되지만 **원본 파일(모델 · 텍스처 · 프리팹 등)을 저장소에 올려 다른 사람이 받을 수 있게 하면 안 됩니다.**

| 항목 | 내용 |
|---|---|
| 규칙 (12-10) | **저장소에 올리지 않음.** `.gitignore`에 지금 임포트 경로 `/[Aa]ssets/[Ss]ynty/` · `/[Aa]ssets/[Ss]ynty.meta`와 12-09 옛 경로 `/[Aa]ssets/[Aa]rt/[Ss]ynty/` · `.meta`가 다 있음. 저장소는 지금 **비공개**지만, 나중에 포트폴리오로 공개할 때 히스토리를 다시 쓰지 않으려고 비공개일 때도 올리지 않음(한 번이라도 커밋하면 파일을 지워도 기록에 남음) |
| 저장소에 올라가는 것 | 우리가 만든 파일만: 씬, `Hammer.prefab`, 변형 프리팹 `PlayerModel` · `ChipGuardModel`, `Monster.prefab`, 아레나 재질 4개, `Mesh_ArenaFloor`(코드로 만든 우리 메시). 이 파일들에는 Synty 메시 · 텍스처 데이터가 없고 **GUID로 가리키기만** 함(+ 우리가 정한 뼈 회전 · 위치 · 배율 · 색) → 공개할 때도 뺄 필요 없음. Synty 없이 열면 모델이 비거나 분홍색으로 보임 |
| 원본 수정 여부 (12-10 확인) | 원본은 고치지 않음(변형 프리팹 · 새 재질 · 씬 인스턴스로만 씀). 수정 시각이 바뀐 파일은 `PolygonCasino/Materials/Misc/Glass_01.mat` 하나뿐이고, Asset Store 패키지 원본과 비교하니 URP가 처음 불러올 때 한 **자동 업그레이드**(버전 7 → 10, 기본값 4줄 추가, 모습 같음). 다른 PC에서 임포트해도 똑같이 일어남 |
| 다른 PC에서 이어서 작업할 때 | clone · pull만 하면 Synty가 없으므로 PC마다 넣어야 함. **방법 1 (정석):** Unity에 같은 계정으로 로그인 → **Window → Package Manager → My Assets** → **POLYGON Casino**와 **POLYGON Generic** 둘 다 다운로드 · 임포트(Casino 재질이 Generic 셰이더를 씀), 경로는 기본 `Assets/Synty/` 그대로. GUID가 같아서 씬 · 프리팹 · 재질 연결이 저절로 살아남(임포트 전에 열면 비거나 분홍색, 임포트하면 돌아옴). **방법 2 (빠름):** 이 PC의 `Assets/Synty/` 폴더와 `Assets/Synty.meta`를 USB · 개인 클라우드로 같은 자리에 복사. **`.meta`를 꼭 같이**(빠지면 GUID가 새로 생겨 연결이 끊김), Unity를 열기 전에 넣기. 한쪽에서 Synty를 업데이트했으면 다른 PC도 같은 버전으로 맞춤 |
| Synty 없이 연 씬 · 재질 (12-11) | Synty가 없을 때 연 씬 · 프리팹 · 재질은 **저장하지 않음**. 아레나 재질 3개가 텍스처 연결이 빈 채로 저장된 적이 있고, 씬을 그대로 저장하면 Synty 프리팹 인스턴스의 Transform 번호가 새로 매겨짐. Synty를 임포트한 뒤에는 씬을 디스크에서 다시 열고(File → Open Scene 또는 에디터 재시작) 작업. 이미 저장했다면 `git restore`로 되돌림 |
| 커밋 전 확인 | `git status`에 `Assets/Synty`가 안 보이는지. 다른 경로로 임포트했다면 `.gitignore`에 그 경로도 추가 |
| 공개로 바꿀 때 | README에 "Synty POLYGON Casino · Generic 필요"를 적고 스크린샷 · 영상 · 빌드를 같이 올림. 공개 전에 Synty 라이선스 문서로 참조 파일 공개 · 화면 공개 조건을 한 번 더 확인. 12-09에 덮어쓴 옛 커밋은 GitHub가 커밋 번호로 한동안 열 수 있게 남겨 두므로, 완전히 지우려면 공개 전에 GitHub 지원팀에 캐시 삭제 요청 |
| 지난 조치 (12-09) | 옛 경로 `Assets/Art/Synty/`를 `.gitignore`에 넣고 `git rm --cached`로 추적 해제(7,771개). Synty를 임포트했던 커밋을 Synty 없이 다시 만들어 `37c3a21`로 바꾸고 force push → 지금 히스토리 어디에도 Synty 없음. 옛 커밋을 받은 PC는 **pull 하지 말고** `git fetch` 후 `git reset --hard origin/main`(그냥 pull하면 옛 커밋과 merge되어 Synty가 다시 올라감). 같은 날 로컬 Synty도 지웠다가(5-1 에셋 적용 방식) 12-10에 `Assets/Synty/`로 다시 임포트 |
| 크레딧 | 이전 임시 에셋(PSX Casino Kit Free, CC BY 4.0)은 삭제해서 게임 크레딧 표기 불필요. 옛 커밋(12-04 ~ 12-09)에는 남아 있지만 CC BY는 공유를 허용하고, 파일이 있던 커밋마다 크레딧 문구가 든 `LICENSE.txt`가 같이 있어서 그대로 둠. Synty는 빌드에 쓰게 되면 라이선스 조건을 다시 확인 |

---

# 7. 변경 기록

커밋 메시지가 아니라 각 커밋에서 실제로 바뀐 파일을 기준으로 적었습니다.

| 날짜 | 커밋 | 실제 변경 내용 |
|---|---|---|
| 2026-12-03 | `9df9945` | Unity 6 URP 템플릿으로 프로젝트 생성 (`SampleScene`, `InputSystem_Actions`, PC · Mobile 렌더러 설정, 빈 `PlayerController`) |
| 2026-12-03 | `51b9fcc` · `8ce7350` | README 작성 · 수정 |
| 2026-12-03 | `42e9811` | 패키지 추가: Entities · Entities Graphics · Unity Physics · HierarchyDecorator. `PlayerStat` SO(스탯 필드), 빈 `Relic` 클래스 |
| 2026-12-03 | `832a730` | `SampleScene` 정리 (템플릿 오브젝트 삭제, `Camera` · `Light` · `Player` · `Sound` 그룹) |
| 2026-12-03 | `e68de42` | HierarchyDecorator 설정 |
| 2026-12-04 | `98fc1c9` | `PlayerController` WASD 이동(CharacterController, Entities 참조 제거), `PlayerStat.asset` 생성, UI Toolkit 시험(`Sample.uxml` · PanelSettings · 런타임 테마), 카지노 에셋(Godot용) 추가, 씬에 `Room`(Plane · ProBuilder Pipe) · Spot Light · Global Volume · `UI` |
| 2026-12-07 | `d1e00c8` | 기획서 추가. `Dice` · `PlayerDice` 굴림 로직, `Roll` 입력(방향키) 추가, 발밑 숫자(`DiceUI`: Quad + TMP 3D), `AimPreview` + `AimFan` 셰이더 + 에디터 메뉴, NotoSansKR 폰트 + `DefaultFontSetup`, 머티리얼 4종, TMP Essential Resources. `SampleScene` → `Dice.unity`로 이름 변경, UI 파일을 `Assets/Assets/UI`로, 카지노 에셋을 `Assets/Assets/`로 이동 |
| 2026-12-07 | `175a67e` | 이 작업현황 문서 추가 |
| 2026-12-07 | `36508e4` | 스크립트를 `Player/` · `SO/` · `Monster/` 폴더로 분리, `Monster.cs` · `PoolManager.cs`(빈 템플릿) 추가. 씬에 `Monster_Ex`(캡슐 5개 + `Monster.cs`) · `Monster_Pool`(빈 오브젝트) 추가, 빈 `Boss` 오브젝트 삭제. NotoSansKR 폰트 에셋 갱신 |
| 2026-12-08 | `b8df92f` | 작업현황 문서 검수: 커밋별 실제 변경 · 현재 씬 · 에셋 · 설정 기준으로 다시 작성 |
| 2026-12-08 | `b8df92f` | 결정 사항(5-1) 반영. 기획서 수정: 용어표 코드명, 3-3 코드 예시(`Dice` · `DiceFaces`), 십자 그리는 방식, 5절 폴더 · 스크립트 · enum (`JudgeDie` · `RollDirection` · `EnemyBase` · `_Project` 삭제) |
| 2026-12-08 | `b8df92f` | 정리 작업(3-2 해결됨): 시작 면, `CrossNetView` 분리, `PlayerConfig` · `SwingConfig`, `Monster` → `Enemy`, 방향키 버튼 액션 4개, 씬 콜라이더 6개 제거, 십자 칸 0.8m, 부채꼴 노란색, asmdef + 주사위 단위 테스트 |
| 2026-12-08 | `fa13f20` | `PlayerController` 굴림 입력을 `Roll`(2D Vector) 하나로 되돌림 (버튼 액션 4개 취소). 이동 속도 · 쿨다운은 `PlayerConfig.moveSpeed` · `SwingConfig.baseSwingDuration`에서 읽음 |
| 2026-12-09 | `4337f67` | `Dice.ShuffleTo` · `FaceAt` · `Directions`, `DicePair` · `PairRole` · `PairEffectType`, `PairTracker`(+ `CellMark`), `PairConfig` 스크립트 추가. 테스트 `DiceTests` +6 · `PairTrackerTests` 15 → EditMode 25개 모두 통과 (배치 모드, 복사본). 일부러 넣은 버그 3개(차지 회전 거울상 · 켜진 램프 재발동 · 은색 기준 면 오류)를 테스트 8개가 잡는 것도 확인. 기획서 3-3 · 3-5 코드 예시를 실제 코드에 맞춤 |
| 2026-12-09 | `4337f67` | 프로젝트 정리(높음): 카지노 키트에서 Unity가 못 쓰는 파일 정리(에디터 콘솔의 "Blender could not be found" 오류 원인 `.blend` 포함), Entities · Entities Graphics · Unity Physics 패키지와 `EntitiesClientSettings.asset` 제거(5-2 ECS 질문 → 안 씀으로 결정), `.gitignore`에 `UIElementsSchema/` · `.idea/` · `*.blend1` 추가 후 추적 해제, README 패키지 목록 수정. 컴파일 오류 0 · EditMode 25개 통과 |
| 2026-12-09 | `4337f67` | 프로젝트 정리(재검수 높음 · 중간): `PlayerController`의 `!TryGetComponent` → `== false`, `Cooldown` → `swingElapsedTime`(이름 규칙 · 뜻에 맞춤), 안 쓰는 패키지 Unity Version Control(collab-proxy) · Multiplayer Center · Visual Scripting 제거, URP 템플릿 안내 `TutorialInfo/` · `Readme.asset` 삭제. 컴파일 오류 0 · EditMode 25개 통과 |
| 2026-12-09 | `4337f67` | 프로젝트 정리(재검수 낮음): 빈 `Relic.cs` 삭제, 품질 단계 `Mobile`과 `Mobile_RPAsset` · `Mobile_Renderer` 삭제(PC 단계만 남김), 기본 창 해상도 1024×768 → 1920×1080, `Assets/Assets/` → `Assets/Art/`(`AimPreviewCreator` 경로 · 기획서 5 폴더 구조 같이 수정). `PoolManager.cs`와 `Sample.uxml`은 각각 웨이브 · 램프 UI 작업 때 채우거나 교체. `companyName`(`DefaultCompany`)은 첫 빌드 전에 정함 |
| 2026-12-09 | `4337f67` | 단위 테스트 삭제: `Assets/Tests/`(`DiceHammer.Tests.EditMode.asmdef` · `DiceTests` · `PairTrackerTests`, 테스트 25개). 굴림 · 조합 규칙은 이제 플레이로 확인. Test Framework 패키지는 다른 패키지가 필요로 해서 남음 |
| 2026-12-09 | `4337f67` | 결정 3가지(5-1): 방향키 = 버튼 액션 4개(`PlayerSwing`이 받음)(→ 같은 날 취소, `Roll` 액션 하나 유지 · 아래 "조작감 수정"), `PairTracker`는 `PlayerDice`가 보관, 적 이동 = CharacterController. 기획서 5절 주요 스크립트 표 반영. 적 이동에 NavMesh를 안 쓰므로 AI Navigation 패키지 제거 (제거 직후 HierarchyDecorator가 아이콘 목록을 다시 만들며 NullReferenceException 1번, 다음 리로드부터는 안 남) |
| 2026-12-09 | `4337f67` | 문서 검수 반영: 기획서 3-5 `PairTracker` 예시에 `random` 필드, 5절 `PickEffect(role, previous, random)` · 폴더 트리 `Player/`(`DicePair` · `PairTracker` · `CrossNetView`), 이 문서 기준 시점 · 1단계 진행 수 갱신. 기획서 그림 3장을 지금 용어로 다시 만들어 `Assets/Doc/DiceHammer_images/`에 넣음, 원본 없는 `10_prototype_screen.png` 참조 삭제 |
| 2026-12-09 | `4337f67` | 기획서 그림 원본(HTML 4개 + `render_images.ps1`)을 저장소 밖 기획 폴더에서 `Assets/Doc/DiceHammer_source~/`로 옮겨 옴 (앞으로 그림은 저장소 안에서만 고침). `02_crossnet_hud` 고침: 세븐 램프 → 조합 램프(칸마다 짝 · 효과 이름, 역할 색 금색 · 보라 · 연두), 금색 칸 설명 = 지금 치면 조합 완성(두 번 전 1 + 6). 기획서 3-3 십자 표시 끝에 이 그림 추가 |
| 2026-12-09 | `37c3a21` | 조작감 수정: 방향키를 누른 채 다른 방향키를 눌러도 굴림(`Roll` 액션 하나는 유지, 2D 합성 바인딩의 키를 하나씩 읽음 · 나중에 누른 키 우선), 스윙 중 입력 버퍼 0.15초 → **1초**(기획서 3-1 · 4-1 · 5 같이 수정), 이동 가속 60 · 감속 80 m/s², 스윙 중 이동 30%, 모델 회전(`body` 연결 시, 초당 1080°). `PlayerConfig`에 `moveAcceleration` · `moveDeceleration` · `turnSpeed` 추가 |
| 2026-12-09 | `37c3a21` | 스윙 쿨다운 분리: `SwingConfig.swingCooldown` 1초 추가. 다음 스윙은 쿨다운으로 막고(입력 버퍼도 쿨다운이 끝날 때 씀), 스윙 중 이동 30%는 그대로 `baseSwingDuration`(0.32초) 동안만. 기획서 3-1 · 4-1 · 5 반영 |
| 2026-12-09 | `37c3a21` | 입력 버퍼 1초 → 0.2초: 버퍼가 쿨다운(1초)만큼 길어서 스윙 직후에 누른 키가 거의 1초 뒤 이동 중에 갑자기 나갔음. 이제 쿨다운이 끝나기 0.2초 전부터 누른 키만 씀. 기획서 3-1 · 4-1 · 5 반영 |
| 2026-12-09 | `37c3a21` | `Scripts/` 정리(주니어 레벨 문법으로): 빈 `PoolManager.cs` 삭제(웨이브 작업 때 다시 만듦), `DicePair.cs`를 `PairTracker.cs`에 합침. `PairTracker` · `PairConfig`는 `System.Random` 주입 대신 `Random.Range`, `TryBreak`는 out 3개 → 터진 칸 번호 반환, 중복 필드+프로퍼티를 자동 프로퍼티로. `Dice`는 `new(...)` 축약 · 예외 던지기 · `FindDirection` 제거. `AimPreview`는 `Reset` · `OnValidate` · `MaterialPropertyBlock` 대신 `Start`에서 한 번 설정. `Enemy`는 안 쓰는 using 2개 제거 · `Player` → `player`(`FormerlySerializedAs`로 씬 연결 유지). `EnemyConfig`에서 `hp`(적마다 바뀌는 값) · `maxSpeed`(안 씀) 제거. 기획서 3-3 · 3-5 코드 예시를 실제 코드로 교체, 5절 폴더 트리 수정 |
| 2026-12-09 | `37c3a21` | 바로 위 네 줄(조작감 수정 · 스윙 쿨다운 · 입력 버퍼 · `Scripts/` 정리)과 함께 커밋된 것: `EnemyConfig.cs` · `EnemyConfig.asset` 처음 만듦(`maxHp` · `attack` · `speed`, 체력 100 · 공격 5), `PairConfig.asset` 만듦(기획서 3-5 값). `psx-casino-kit-demo` 삭제, Shader Graph 17.3 패키지 추가(Synty 셰이더용), `.gitignore`에 Synty 규칙. Synty 에셋은 로컬에만 임포트(커밋에 없음, 6-1) |
| 2026-12-09 | `d07e75a` | 적 시험: 씬 `Monster_Ex` 캡슐 5개 삭제, `Monster_Pool` → `Enemy_Pool`, `Assets/Art/Prefab/Monster.prefab` 추가, `EnemyPool.cs` 추가(O/P 테스트 키) |
| 2026-12-09 | `d07e75a` | 검수 후 결정 반영(5-1): Synty 폴더를 `.gitignore`에 넣고 git 추적 해제(로컬 파일은 그대로). `Enemy` · `Monster.prefab`을 Rigidbody · CapsuleCollider → **CharacterController**로(`Spawn(위치, 대상)` 추가, 플레이어는 풀이 한 번만 찾아 넘김, 안 쓰는 using · 빈 `Update` 정리). `EnemyPool`을 Get/Return 풀로 다시 씀(Queue, 모자라면 추가 생성, 꺼낼 때 위치 · 대상 지정) → 10번째 뒤 배열 범위 오류 · 되돌리기 한 칸 어긋남 해결. `PoolManager` 공용 풀 결정 취소 → `EnemyPool`(종류별 풀), 기획서 용어표 · 5절 수정. 이 문서의 기준 커밋 · 1절 · 2절 · 3-1 #4 · 4절 7 · 10번 갱신. 컴파일 오류 0, 플레이 확인은 안 함 |
| 2026-12-09 | `d07e75a` | 기획서 대조 검수 반영: ① `PlayerController` 스윙 중에는 `Facing`이 안 바뀜(3-4). ② `EnemyConfig.asset` → `EnemyConfig_ChipGuard.asset`(GUID 유지), 칩 경비원 값 체력 100 → 60 · 공격 5 → 10, `attackRange` 1.2 추가. ③ `Enemy`의 `stopDistance` 필드 삭제 → `EnemyConfig.attackRange` 사용(프리팹 값도 삭제). ④ `CrossNetView`가 `PlayerConfig.crossCellSize`로 `DiceUI` 배율을 정함(지금 값 0.8이면 그대로, `DiceUI` 피벗이 가운데 칸이 아니라 다른 값은 위치 정리 후). ⑤ 기획서 5절: `EnemyData` → `EnemyConfig` ×4, `PairConfig` 줄을 실제 코드(`PickEffect(role, previous)`)에 맞춤. 컴파일 오류 0 |
| 2026-12-09 | `d07e75a` | 나머지 검수(Editor · 셰이더 · 입력 · 씬 연결 · 설정) 반영: `DefaultFontSetup` · `AimPreviewCreator`를 주니어 레벨 문법으로(`??` · `var` · 람다 · `///` 주석 제거, 동작 같음). 결정: 입력 템플릿 잔여물은 대시 · 차지 때 정리(3-1 #16), `DiceUI` 재배치는 카메라 45° 작업 때(4-1 3번), 레이어(`Enemy` · `CrossNet` · `Telegraph`)는 필요할 때(4-1 6 · 8번). Synty 에셋 문제(다른 PC 재임포트 · `Assets/Synty/` 기본 경로)는 보류. 컴파일 오류 0 |
| 2026-12-09 | `d07e75a` | 두 문서 검수(git · 씬 · 에셋 대조): 이 표의 "—" 15줄에 실제 커밋 번호(`b8df92f` · `fa13f20` · `4337f67` · `37c3a21`)를 채움, `37c3a21` 줄에 `EnemyConfig` · `PairConfig.asset` 생성 추가, "결정 3가지" 줄에 버튼 액션 4개 취소 표시. 3-2 해결됨에 "(→ 이후 변경)" 표시(테스트 삭제 · 캡슐 삭제 · 쿨다운 분리), 4절 진행 수 5개 진행 중 · 8개 시작 전, 4-1 13번 `PairConfig.asset` ✅, 2-2 `DiceUI` 구조(대각선 + 부모 45°, 피벗 왼쪽 칸, 전체 약 2.47m). 기획서 1절 조작에 `Esc` 추가. 기획서 3-3 · 3-5 코드 예시는 실제 코드와 같음을 확인 |
| 2026-12-09 | `d07e75a` | 프로젝트 기획서 대조 검수 반영: ① 부채꼴이 십자보다 위(발 + 0.02 > 십자 바닥 + 0.03)라 숫자를 덮던 것 → `Player`를 바닥에 내림(월드 y 1.117 → 1.0, 아래 끝 = 바닥) · `DiceUI` 높이 = 발 + 0.04m · 부채꼴 = 발 + 0.02m(십자 아래, 기획서 3-3). 적도 플레이어 높이로 나오므로 같이 바닥에 섬. ② `Mat_Dice` 초록 → 어두운 회색, 십자 숫자 검정 → 흰색(3-3 "초록 안 씀 · 어두운 받침"). ③ `PlayerDice`의 굴림 `Debug.Log` 삭제, `CrossNetView`의 `$"..."` → `ToString()`. ④ `Move`의 템플릿 바인딩(XR · 조이스틱)은 3-1 #16에 기록만. 씬 변경은 열린 에디터에서 바꾸고 저장함, 컴파일 오류 0. 플레이 확인 안 함 |
| 2026-12-09 | `37c3a21` | Synty를 히스토리에서 뺌(저장소 공개 유지): Synty를 임포트했던 커밋을 같은 작성자 · 날짜 · 메시지로 Synty 없이 다시 만들고 `.gitignore` 규칙을 넣음 → force push. 이 표 · 6-1의 커밋 번호를 새 번호로 바꿈. 옛 커밋은 로컬 백업 브랜치에 잠시 두었다가 force push 확인 후 삭제 |
| 2026-12-09 | `d07e75a` | force push 전에 pull을 해서 GitHub의 옛 커밋과 merge가 시작됨(Synty 7,758개가 다시 "추가"로 올라가고 `.meta` 충돌) → 커밋 없이 merge만 해제(`git reset`, 작업 파일 · 로컬 Synty 유지. `merge --abort`는 Synty 파일을 지워서 안 씀), 충돌 표시가 들어간 `.meta` 3개(`EnemyConfig_ChipGuard` · `PairConfig` · `Synty`) 복구, 되살아난 옛 `EnemyConfig.asset`(GUID 중복) 삭제. 그 뒤 force push 완료 → 로컬 = GitHub = `37c3a21`, 백업 브랜치 삭제. Unity 오류 0 (git 파일 변경은 없고 이 기록만 이 커밋에 들어감) |
| 2026-12-09 | `d07e75a` | 에셋스토어 에셋 전부 삭제(5-1 에셋 적용 방식): `Assets/Art/Synty/`(PolygonCasino · PolygonGeneric · SyntyPackageHelper, 약 409MB) · `Synty.meta`를 휴지통으로. 쓰는 곳 없음 확인(씬 · 프리팹 · 머티리얼 · 설정의 GUID 대조). 다른 에셋(TMP · NotoSansKR · HierarchyDecorator 설정 · 직접 만든 머티리얼 · 셰이더)은 에셋스토어 것이 아니라 그대로. 프로토타입은 기본 오브젝트로 만듦. Unity 리프레시 후 컴파일 오류 · 경고 0 (git 파일 변경은 없고 이 기록만 이 커밋에 들어감) |
| 2026-12-09 | `be3918e` | 카메라 작업(4-1 3 · 4번): `Scripts/Camera/CameraFollow.cs` 추가(정사영 50° · 45°, 화면 세로 15m, 데드존 4 × 3m 밖으로 나갈 때만 따라감, 에디터 초록 상자 기즈모). 씬 `Camera` 부모 회전 0, `Main Camera` 정사영 + `CameraFollow` 연결. `PlayerController` 화면 기준 이동(입력 × `cameraYaw` 회전) · `Facing` 8방향(`SnapTo8Directions`) · 처음 바라보는 방향 = 화면 위. `DiceUI` 재배치: 가운데 칸을 원점에, 칸을 십자 모양으로 똑바로(틈 없이 2.4m), 이름 `DiceQuad_Center` 등, `CrossNetView`가 `cameraYaw`로 십자 회전. 결정 2개(5-1: 데드존, 화면 15m). 기획서 3-2 · 4-1 표 · 5절 · 7절 수정. 확인: 컴파일 오류 0, 플레이 모드에서 W/A/S/D가 화면 위/왼쪽/아래/오른쪽으로 이동, 데드존(1.5m 이동 → 카메라 그대로, 5m → 나간 3m만 따라감), 십자 ↑ 칸이 화면 위. 방향키 굴림은 명령줄 키 입력이 안 잡혀 확인 못 함(굴림 코드는 안 바꿈) |
| 2026-12-09 | `be3918e` | 리팩터링(동작 같음): 카메라 방위 회전 `Quaternion.Euler(0, cameraYaw, 0)` 6곳 → `PlayerConfig.GetScreenRotation()` 하나로. `PlayerController.UpdateMove`를 `UpdateFacing` · `UpdateMove` · `TurnBody`로 나눔(입력은 `Update`에서 한 번 읽음), 입력 기준값 `MoveInputThreshold` 상수, 스윙 · 쿨다운 주석 정리, `Facing` 초기값은 `Awake`에서만. `CameraFollow`의 `GetScreenRight` · `GetScreenUp` 삭제. 확인: 컴파일 오류 0, 플레이 모드에서 WASD 방향 · `Facing` · 데드존 · 십자 방향이 리팩터링 전과 같음 |
| 2026-12-09 | `be3918e` | 바닥 패턴: 단색 바닥이라 이동 · 카메라 이동이 안 느껴져서 `Assets/Art/Texture/Tex_FloorChecker.png`(1m 칸 체커) 만들고 `Mat_Plane`에 타일링 20으로 적용 |
| 2026-12-09 | `be3918e` | 데드존 크기 4 × 3m → **8 × 4.5m** (에디터에서 직접 플레이해 보고 정함). `CameraFollow` 기본값 · 씬 값 · 기획서 3-2 · 4-1 표 · 5절, 이 문서 1 · 2 · 4 · 5절 수정 |
| 2026-12-09 | `be3918e` | 읽기 쉽게 정리(동작 같음): ① 회전 · 내적 · 각도 계산을 `PlayerConfig.ScreenToWorld` · `WorldToScreen` 두 함수로 감춤 → `PlayerController` · `CameraFollow`는 화면 기준 x · y만 다룸(`Vector3.Dot` · `Atan2` 제거). ② 8방향 맞춤을 각도 계산 대신 "축마다 0.38(22.5°)보다 기울면 ±1"로 (→ `9357b88`에서 각도 계산으로 되돌림). ③ `swingElapsedTime = float.MaxValue` → `Awake`에서 `swingCooldown`으로 시작. ④ 합치기: `PlayerController`의 `UpdateFacing` · `UpdateMove` · `TurnBody` → `UpdateMove` 하나(1~4 순서 주석), `CameraFollow`의 `MoveCamera` · `GetOutside` · `Awake` → `Start` · `LateUpdate` 안으로, `PairConfig.GetEffects` → `PickEffect` 안으로, `viewHeight`(12) · `viewHeightNormal`(15) → `viewHeight` 15 하나. ⑤ 안 쓰는 SO 필드 21개 삭제: `PlayerConfig` 체력 · 대시 · 설정 화면 값, `SwingConfig` 자동 조준 · 차지 · 환호 스윙, `EnemyConfig` `maxHp` · `attack` (값은 기획서 4 · 5절에 있음, 기능 만들 때 추가. 기획서 5절 표에 이 규칙 추가). 에셋 3개 다시 저장. 확인: 컴파일 오류 0, 플레이 모드에서 WASD · `Facing` · 8방향 경계(22.5° · 67.5°) · 데드존(8 × 4.5) · 화면 세로 15m 이전과 같음 |
| 2026-12-09 | `06deae1` | `EnemyPool` 최대 수: `poolCount`(30)보다 많이 꺼내려 하면 더 만들지 않고 `Get`이 `null`을 돌려줌(`CreateEnemy`는 `Awake`에서만). `EnemyPool` 주석 추가(테스트 키 설명). 이 문서 2-2의 `poolCount` 10은 잘못 적힌 것이라 30으로 고침(씬 값은 원래 30). 확인: 컴파일 오류 0, 플레이 모드에서 35번 꺼내기 → 30마리 · `null` 5번 · 풀 크기 30 유지, 하나 돌려놓으면 다시 꺼내짐 |
| 2026-12-09 | `9357b88` | `PlayerController.SnapTo8Directions`: "축마다 0.38보다 기울면 ±1" → `Atan2`로 각도를 구해 45° 단위로 반올림한 뒤 `Cos` · `Sin`으로 방향을 만듦. 8방향 경계(22.5° · 67.5° …)는 같음. 이 문서는 고치지 않았음(아래 줄에서 반영) |
| 2026-12-09 | `c1ff52b` | 작업현황 검수(`9357b88` 기준, 스크립트 · SO 에셋 · 씬 · 프리팹 · 머티리얼 · 입력 · 패키지 · 빌드 · 레이어 · 렌더러 대조): 기준 시점을 `9357b88`로, 7절의 "—" 6줄에 실제 커밋(`be3918e` 5줄 · `06deae1` 1줄)을 채움, `9357b88`(8방향 `Atan2`) 줄 추가와 2-1 `PlayerController` 설명 수정, 2-3 패키지에 Rider · Visual Studio 추가. 머리말 · 6절에 "Unity CLI 설치됨 → 에디터를 조작해 구현 · 검수 가능" 추가(`unity status`로 연결 확인). 나머지 1 ~ 6절 내용은 프로젝트와 같음. 같은 커밋에 `NotoSansKR-Regular SDF.asset`도 들어감(동적 아틀라스의 글리프 목록이 비워짐. 에디터가 쓸 때 다시 채우므로 동작 영향 없음) |
| 2026-12-10 | `d0ae806` | 작업현황 검수(`c1ff52b` 기준, 스크립트 · SO · 씬 · 프리팹 · 입력 · 렌더러 · 패키지 대조, `unity recompile` 오류 0): 기준 시점 `c1ff52b` · 2주차로, 위 줄 커밋 번호 채움, 2-1 `EnemyConfig` "지금 체력은 `Enemy`가 가짐" → `Enemy`에는 아직 체력 없음, 3-1 #16 게임패드는 이동 방향만 아날로그이고 `Facing`은 8방향. 기획서 3-3 · 3-5 코드 예시 = 실제 `Dice.cs` · `PairTracker.cs`(diff로 확인) |
| 2026-12-10 | `d0ae806` | `EnemyPool` 기다리는 적 `Queue` → `List` (나와 있는 적과 같은 자료형으로). `Get`은 맨 뒤에서 꺼냄(`RemoveAt(Count - 1)`), `Return`은 `Add`. 동작 같음 |
| 2026-12-10 | `d0ae806` | 임시 해머(5-1 에셋 적용 방식대로 기본 도형): `Assets/Art/Prefab/Hammer.prefab` + 머티리얼 3개. 씬 `Player` 아래에 `Body`를 만들어 `PlayerController.body`에 연결하고 `Hammer`를 오른손 자리에 둠. 스윙 동작은 `PlayerSwing` 작업 때 `Hammer` 루트를 돌려서 만듦. 확인: 플레이 모드 캡처에서 캐릭터 오른쪽에 해머가 보임. 같은 캡처에서 위 칸(5)이 캐릭터에 가려지는 것도 확인됨 → 4-1 6번(Render Objects) 필요 |
| 2026-12-10 | `d0ae806` | `EnemyPool` 테스트 키 F1(나와 있는 적 수) · F2(기다리는 적 수) 로그 추가. 태그 `Pool` 추가 · `Enemy_Pool`에 붙임(쓰는 코드 없음). `PlayerSwing.cs` 껍데기 추가(namespace 없음, 씬에 안 붙음) |
| 2026-12-10 | `d0ae806` | 검수 반영: 이 문서 머리말 · 2-1(`PlayerSwing` 줄, `EnemyPool` F1/F2) · 2-3 태그 수정. `PlayerSwing` 안 쓰는 using 2개 삭제, 주석을 지금 용어(조합 · `PairTracker.TryBreak`)로 고침, 경우의 수 360 → 30(순서 있음) · 15(순서 없음), 짝은 첫 사이클만 합 7이고 효과는 역할별 8종에서 뽑는다는 점 적음. `EnemyPool` F1/F2 로그에 설명 붙임. 해머 프리팹 · 머티리얼 3개를 git에 추가(씬이 참조함). 컴파일 오류 0 |
| 2026-12-10 | `d0ae806` | **`PlayerSwing` 구현**(4-1 7번): 방향키 입력 · 버퍼 · 쿨다운을 `PlayerController`에서 옮김, 선딜 0.1 · 판정 0.05 · 후딜 0.15, 판정 구간에 부채꼴 안의 적 모음, 판정 끝에 `TryBreak`(헛스윙은 기록만), 해머 젖힘 → 내려찍기. `PlayerDice`가 `PairTracker`를 만들어 보관 · `Tick`. `SwingConfig.baseSwingDuration`(0.32) → `windupTime` · `activeTime` · `recoveryTime` + `SwingDuration`. `PlayerController`는 이동 · 바라보는 방향만, `FootPosition` 추가. 씬: `Player`에 `PlayerSwing` 붙이고 `SwingConfig` · `Hammer` 연결, `PlayerDice.pairConfig` 연결 |
| 2026-12-10 | `d0ae806` | 전체 코드 검수 반영: 주석에서 "(기획서 x-x)" 절 번호를 빼고 핵심 한 줄 + 짧은 설명으로, 밸런스 수치 반올림 규칙(기획서 18곳), 판정 = 적 중심 기준, 해머를 몸 안쪽으로 내려찍기, `AimPreview` · `CrossNetView`는 SO를 자기 칸으로, `EnemyPool`은 태그 대신 `player` 칸, `CameraFollow` 칸을 `private`으로, `PairTracker.Cycle` 삭제 |
| 2026-12-10 | `d0ae806` | 프로토타입 우선(5-1): 차지 스윙 · 면별 스윙 시간 보류. 은색 칸(`IsSilverCell` · `CellMark`) · `IsSevenSum` · `Editor/AimPreviewCreator.cs` 삭제, 금색 칸은 `GetGoldCells`로 |
| 2026-12-10 | `d0ae806` | **합 7 짝 고정**(5-1): 새 조합 추첨(`RollPairs` · `Shuffle` · `IsSameSplit` · `HasPair`) · `PairRole` · 효과 5종 · `PairConfig`의 효과 후보와 `PickEffect` 삭제, `firstPairs` → `pairs`, `TryBreak`는 `out 잭팟`만. `PairConfig.asset` 효과 번호 맞춤. 두 문서를 지금 코드와 결정에 맞춰 갱신(기획서 3-3 · 3-5 코드 예시 = 실제 `Dice.cs` · `PairTracker.cs`), 기획서 그림 `02_crossnet_hud` 문구 "8초 잠금 뒤 새 조합" → "다시"로 고쳐 다시 찍음. 확인: 컴파일 됨, 1 → 2 → 6 → 5 → 3 → 1 → 4 순서로 램프 0 · 1 · 2 → 잭팟 · 잠금, 플레이 모드에서 3 → 6 스윙 "조합! 1·6 ChainBlast (램프 0)" |
| 2026-12-10 | `d0ae806` | 입력 · 스윙 나누기: `PlayerController`가 `Update`에서 `UpdateMove` → `UpdateSwing`을 부름. 방향키 읽기 · 입력 버퍼를 `PlayerSwing`에서 `PlayerController.UpdateSwing`으로 옮기고, `PlayerSwing`은 스윙 동작 · 판정 · 조합만(`Swing`을 public으로, 쿨다운은 `CanSwing`으로 알려 줌). 씬 `PlayerController.swingConfig` 연결. 확인: 컴파일 됨, 플레이 모드에서 버퍼에 → 를 넣으면 컨트롤러가 휘둘러 3, 쿨다운 뒤 다시 넣으면 6 → "조합! 1·6 ChainBlast (램프 0)" |
| 2026-12-10 | `d0ae806` | 코드 검수 반영(효율적이면서 쉬운 코드): ① `PlayerSwing` 해머 자세 회전을 `Awake`에서 한 번 만듦(매 프레임 `Quaternion.Euler` 안 함). ② `PlayerController` 입력 버퍼를 방향 칸 하나로(`hasBufferedRoll` 삭제, `(0, 0)` = 비어 있음). ③ `PairTracker.FindSlot` → private. ④ `PlayerSwing.Update` → `Tick()`, `PlayerController.UpdateSwing` 끝에서 부름(매 프레임 순서 고정). ⑤ `Dice.ShuffleTo`는 남기고 "차지 보류라 지금은 안 씀" 주석. ⑥ `AimPreview`의 그림자 끄기 코드를 빼고 씬 `Aim`의 MeshRenderer에서 끔. 확인: 컴파일 됨, 플레이 모드에서 버퍼 → 3 → 6 "조합! 1·6 ChainBlast (램프 0)", 쓴 뒤 버퍼 `(0, 0)`, 스윙 뒤 해머가 쉬는 자세(20°, 0°, −10°)로 돌아옴 |
| 2026-12-10 | `d0ae806` | 재검수 반영: 코드 동작 변경 없음. 입력 · 스윙 분리 뒤 어긋난 문서 · 주석을 맞춤 — 기획서 코드 예시(`FindSlot` private, `ShuffleTo` 보류 주석), 3-2 #4 · 4-1 #7("입력 · 버퍼는 `PlayerController`, 쿨다운은 `PlayerSwing.CanSwing`"), 2-1 `PlayerController`(잭팟 잠금 시간은 `PlayerDice.Update`가 따로 줄임), 금색 칸 미리 계산 시점("스윙 시작부터 판정이 끝날 때까지", `GetGoldCells` 주석 · 기획서 3-3). 결정: 잠금 시간 `Tick`은 `PlayerDice`에 그대로, `swingCooldown`이 스윙 전체 시간보다 짧으면 조합 기록이 빠진다는 주석만 둠(코드로 막지 않음). 컴파일 오류 0 |
| 2026-12-10 | `d0ae806` | 일정 다시 짬: 마감 12/15(화), 이번 주는 주말도 작업(6일). 4절에 날짜별 계획 추가 — 12/10 피해 · 적 체력 · 죽음 → 12/11 적 공격 · 넉백 · 플레이어 체력 · 테스트용 자동 스폰 → 12/12 자동 조준 · 면 효과 ① → 12/13 면 효과 ② · 대시 · 첫 빌드(컷 결정) → 12/14 십자 · 램프 · 그리기 순서 → 12/15 히트스톱 · 최종 빌드. 플레이어 체력 · 피격 최소와 자동 스폰은 난이도 테스트에 필요해서 2단계에서 당겨 옴. 튀어오름 · 부채꼴 진한 금색은 여유 되면 |
| 2026-12-10 | `d0ae806` | 조합 짝 다시 검토: 같은 방향 연타로 합 7 짝이 계속 터지는 문제(→ 연타 3타에 램프 2개, 축 한 번 바꿔 잭팟)를 확인했지만 **합 7 유지**로 결정(5-1). 플레이테스트에서 확인하고, 쉬우면 합 7 짝을 뺀 랜덤 짝으로 바꿈(5-3). 코드 변경 없음 |
| 2026-12-10 | `d0ae806` | **해머 휘두르기를 애니메이션으로**(Unity CLI `script eval`로 에디터 조작): `Assets/Art/Animation/`에 `Anim_HammerSwing`(0.3초, 쉼 → 0.1초 젖힘 → 0.15초 내려찍음 → 쉼) · `Anim_HammerIdle` · `AC_Hammer.controller`(`Idle` 기본, `Swing` 끝나면 `Idle`) 생성, `Hammer.prefab` 루트에 Animator 부착. `PlayerSwing`은 `hammer` · `windupAngle` · `slamAngle` · `Slerp` 코드를 지우고 `Swing`에서 `hammerAnimator.Play("Swing", 0, 0f)`만 부름, 씬 연결 · 저장. 확인: 컴파일 오류 0, 플레이 모드(시간 0.02배)에서 `Idle` → `Swing`(젖힘 → 내려찍음 → 복귀) → `Idle` 쉬는 자세 (20°, 0°, −10°) |
| 2026-12-10 | `d0ae806` | **Synty 에셋 적용**(5-1 에셋 적용 방식 다시, Unity CLI `script eval`로 에디터 조작). ① 해머 옆면으로 찍던 것 고침: 스윙이 로컬 X축 회전이라 앞면은 +Z → 머리를 +Z 쪽으로 길게, 주사위를 +Z 면으로. ② `Hammer.prefab` 부품을 Synty 큐 · 금괴 · 주사위로 바꾸고 `Mat_Hammer*` 3개 삭제. ③ `PlayerModel.prefab` · `ChipGuardModel.prefab`(변형 프리팹, 팔 뼈만 돌림, 경비원은 곤봉) 추가, 씬 `Player`와 `Monster.prefab`의 캡슐 메시를 지우고 모델을 붙임(`Mat_Player` 삭제), 해머를 오른손 쥐는 자리 (0.4, −0.03, 0.39)로. ④ `Env/Arena`(팔각 펠트 바닥 · 레일 8칸 BoxCollider · 카펫 · 관중 21 · 슬롯머신 · 테이블 · 벽 · 네온 · 점광원) 추가, `Env/Room` 끔, 재질 4개 · `Mesh_ArenaFloor` 추가. ⑤ 플레이어 · 적 계단 높이 0, 바닥 콜라이더 없음(레일을 밀면 떠오르던 것). 확인: 캡처(전체 · 가운데 · 먼 쪽 · 가까운 쪽 · 자세 근접), 플레이 모드에서 적 5마리 쫓아옴 · 스윙 내려찍기 · 십자 숫자 읽힘 · 플레이어와 적이 레일 안쪽(반지름 약 11.4m)에서 막히고 높이 1.0 유지. |
| 2026-12-10 | `d0ae806` | Synty 저장소 규칙 정리(5-1 · 6-1): `.gitignore`에 지금 임포트 경로 `Assets/Synty/` · `Assets/Synty.meta` 추가(비공개 저장소에도 안 올림, 공개 전환 때 히스토리를 다시 쓰지 않으려고), 주석을 "PC마다 Package Manager로 임포트"로. 6-1을 규칙 · 올라가는 것 · 원본 수정 여부(`Glass_01.mat` URP 자동 업그레이드만) · 다른 PC 작업 방법 · 공개 전환 · 지난 조치로 다시 씀 |
| 2026-12-10 | `d0ae806` | 이 문서 머리말에 Synty 필요 안내와 "Claude에게" 안내 추가: 이 문서 확인 요청에 답할 때 Claude가 맨 앞에 Synty 에셋 임포트를 알려 줌(`Assets/Synty/` 두 폴더가 없으면 임포트 방법, 있으면 한 줄). 문서가 저장소에 있어서 어느 PC · 세션에서든 적용 |
| 2026-12-10 | `d0ae806` | **조합 짝 무작위**(5-1): `PairConfig.pairs` → `slotEffects`(램프 칸 효과만), `PairTracker`가 지금 짝 3개를 들고 판 시작 · 잭팟 때 `RollPairs`(6면 섞어 2개씩, 직전과 같은 나눔이면 다시 섞기 — `Shuffle` · `IsSameSplit`)로 뽑고 `OnPairsRolled` 이벤트를 냄. `UI_Pair`가 `PairConfig` 대신 `PlayerDice.PairTracker`를 읽고 뽑을 때마다 다시 그림(씬 `playerDice` 연결). 확인: 컴파일 오류 0, 플레이 모드에서 2000번 뽑기 = 15가지 고르게(115~156번) · 직전과 같은 나눔 0번 · 합 7 짝 포함 45.8%(이론 46.7%), 잭팟 때 새 짝 · 잠금 · `UI_Pair` 글자 갱신. 기획서 1 · 3-5(규칙 · 예시 · 코드) · 4 · 5 · 6 · 7, 그림 `03_roll_sequence`(뽑힌 짝 ① 2·4 ② 1·6 ③ 3·5 예시) 갱신 |
| 2026-12-10 | `d0ae806` | **검수 정리**(코드 · 주석 · 두 문서): ① `PlayerDice.OnRolled` · `PairTracker.OnPairsRolled`를 `event`로(5-1), `UI_Pair`의 안 쓰는 `using System` 삭제. ② 긴 주석 줄임(`EnemyPool` 테스트 키 · `CameraFollow` 정사영 · `AimPreview.heightOffset` · `SwingConfig.swingCooldown`). ③ 무작위 짝에 맞춰 십자 **면마다 다른 색**, 금색 칸은 테두리만(5-1) — 기획서 3-3 색 · 색약 · 금색 칸, 4-7 조합 각인 표(짝 숫자 → 램프 칸), `FaceData.pairColor` → `faceColor`, 굴림 규칙 예시 문구, 그림 02 · 03 · 04 색과 02의 램프 짝(1·6 · 2·4 · 3·5) · "7" 표시. ④ 기획서 `PairTracker` 코드 예시를 실제 파일과 맞추고 5절 폴더 트리에 `Scripts/UI/` 추가. ⑤ 이 문서: 씬 표에 `Canvas` · `EventSystem`, 1절 HUD · 2-4 HUD · 폴더 구조 · 머리말 갱신, 3-1 #20(임시 UGUI HUD) 추가. 컴파일 오류 0, 플레이 모드에서 굴림 · 십자 숫자 · 짝 표시 확인 |
| 2026-12-10 | `d5a39fa` | **면 · 조합 효과 줄임**(5-1, 코드 변경 없음): 스윙이 모두 0.3초라 **효과가 붙을수록 피해를 낮추는** 기준(피해만 20 · 여러 명 15 · 보조 12~15)으로 면 6개를 다시 맞춤(5 강타 40 → 15, 6 폭발 30 → 15 · 반경 2m, 3 번개 연쇄 2명). 조합 효과는 3칸 그대로 두고 크기만 줄임(연쇄 폭발 = 맞은 적마다 30, 벽꽝 = 6m · 충돌 30, 감전 보호막 = 1겹 6초 + 주변 3m 20). 보호막은 1겹 · 덮어쓰기. 2 연타 경직 · 4 헛스윙 보호막 · 보호막 겹 · 면별 스윙 시간은 2주차 뒤 검토로 뺌. 기획서 3-4(표 · 상태 이상 저항) · 3-5 · 4-2 · 4-7 각인 9종 수치 · 5절 `FaceData` · `PairEffectData` 필드 · `StatType` · `RunState` · HUD · 적(엘리트 경직, 연타 경직) · 7절 테스트 항목을 맞춤. 이 문서: 4절 일정 · 4-1 #11 · 5-2(뒤에 나올 적 체력) · 5-3 |
| 2026-12-10 | `2a3bda5` | 검수(`d5a39fa` 기준): 코드는 컴파일 오류 0, 지난 검수 뒤 바뀐 코드 없음, 주석 길이 괜찮음. 문서만 고침 — 기획서 2절 핵심 루프 '타격 0.3~0.6초' → '0.3초(다음 스윙까지 1초)'(면별 스윙 시간을 뺐으므로), 이 문서 4-4 보류에 '면 효과 세부 규칙' 줄 추가 · 면별 스윙 시간 줄 갱신, 머리말 기준 커밋. `UI_Pair`: F5 짝 로그 테스트 코드 삭제(직접 지움) |
| 2026-12-10 | `4175630` | `UI_Pair` 정리: F5 테스트 코드를 지우면서 안 쓰게 된 `using UnityEngine.InputSystem` 삭제, 2-1 설명에서 "F5 = 짝 로그" 삭제 |
| 2026-12-10 | `4175630` | **카메라 방위 45° → 0°**(5-1): 화면 축 = 월드 축. `PlayerConfig`에서 `cameraYaw` · `GetScreenRotation` · `ScreenToWorld` · `WorldToScreen` 삭제(에셋의 `cameraYaw`도), `PlayerController.ToFloorDirection`(입력 (x, y) → (x, 0, y)) · 처음 `Facing` = +Z, `CameraFollow` 회전 (50°, 0, 0) · 데드존을 월드 x · z로 바로 계산, `CrossNetView` 회전 코드 삭제. 씬: `Main Camera` (50°, 0, 0), `DiceUI` · `Env/Room` 회전 0, 아레나 장식 6묶음(130개)을 원점 기준 −45° 옮김. 컴파일 오류 0, 플레이 모드에서 `Facing` +Z · 십자 · 부채꼴 방향, 데드존 추적(플레이어 (10, 6) → 카메라 중심 (6, 3.75)), 스윙 판정 확인. 기획서 1 · 3-2 · 3-3 · 5절 갱신 |
| 2026-12-10 | `9fa8193` | **대시 시작**(직접): 입력 액션 `Sprint` → `Dash`(`Left Shift`), `Move`의 XR · 조이스틱 바인딩 · `Sprint`의 XR 바인딩 삭제. `PlayerController.Update`에서 `Dash`를 누르고 있으면 쿨다운마다 `transform.Translate`로 한 프레임 이동(미완성), `PlayerConfig`에 `dashSpeed` · `dashCoolTime` · `dashDuration` 추가 |
| 2026-12-11 | `9fa8193` | 검수(`9fa8193` 기준): 컴파일 오류 0. 이 PC는 Synty가 없어 콘솔에 Synty 프리팹 없음 오류 42개(코드 문제 아님). 대시 문제 찾음: 한 프레임만 움직임(약 0.16m) · `Translate`라 레일을 뚫을 수 있음 · 누르고 있으면 반복 · 처음 1초 대시 안 됨 · `public` 필드 · 기획서와 키 · 수치 · 필드 이름 다름. 12/10 일정(피해 · 적 체력)이 밀린 것 확인 |
| 2026-12-11 | — | **대시 고침**(5-1): `PlayerController.UpdateDash`(누른 순간, 이동 입력 방향(8방향) 또는 `Facing`, 0.2초에 3.5m를 `CharacterController.Move`로, 쿨다운 0.8초, 스윙 중에는 안 나감) · `IsDashing` · `RotateBody`(모델 회전을 `UpdateMove`에서 꺼냄, 대시 중에도 돎), 대시 중에는 스윙하지 않고 방향키를 대시 끝까지 버퍼에 둠. `PlayerConfig`: `dashDistance` 3.5 · `dashDuration` 0.2 · `dashCooldown` 0.8(에셋도 저장). 입력: `Dash` = `Space` · 게임패드 `RB`, 템플릿 액션 `Look` · `Attack` · `Interact` · `Crouch` · `Jump` · `Previous` · `Next` 삭제(Unity CLI로 `InputActionAsset` API를 써서 저장). 확인: 컴파일 오류 0, 플레이 모드에서 키 입력을 넣어 봄 — 입력 없이 `Space` = +Z로 3.5m · 0.2초, 대시 중 ↑ = 대시 끝나는 프레임에 스윙(면 5), 쿨다운 안 `Space` 무시, `D` + `Space` = +X로 3.5m, 스윙 중 `Space` 무시, 레일 쪽으로 연속 대시 = x 11.42에서 멈춤 · 높이 1.0 유지. 기획서 5절(`PlayerDash` → `UpdateDash`) · 이 문서 1 · 2-1 · 2-3 · 3-1 #16 · 4절 일정 · 4-1 #12 · 4-4 · 5-1 갱신 |
| 2026-12-11 | — | **대시 검수 · 테스트**: 프레임레이트에 따라 마지막 프레임만큼 더 가던 것 고침(누른 프레임은 시작만, 마지막 프레임은 0.2초 안의 시간만큼만 이동). 플레이 모드 테스트(키 입력을 넣어 봄, `Time.captureDeltaTime`으로 프레임 고정): 30 · 37 · 60 · 144fps 모두 3.500m · 대각선(W + D) 3.500m (0.71, 0, 0.71) · 대시 중 ↑ → 대시 끝 프레임에 스윙 · 쿨다운 안 / 스윙 중 Space 무시 · 스윙 쿨다운 중 대시하고 대시 중 누른 방향키는 쿨다운 끝까지 0.2초를 넘으면 버려짐(기획서 버퍼 규칙대로) · 걷다가 대시하고 손을 떼면 0.2m 미끄러짐(평소 멈출 때와 같음) · 레일 쪽 대시 x 11.42에서 멈춤 · 적 앞 대시는 적에 막힘(5-2 열린 질문 추가). 테스트 도중 이 PC에 Synty가 임포트됨 → Synty가 없을 때 저장된 아레나 재질 3개(`Mat_ArenaFelt` · `Mat_CasinoCarpet` · `Mat_RailWood`)의 텍스처 연결이 비어 있어 커밋된 버전으로 되돌림, 씬의 빠진 프리팹 0개 확인 |
| 2026-12-11 | — | **프로젝트 검수**(Synty 임포트 뒤): 스크립트 15개 다시 읽음(굴림 규칙 · 차지 섞기 · 조합 판정 · 짝 뽑기 · 카메라 데드존 · 풀 확인), 컴파일 오류 0. 에디터로 씬 · 프리팹 연결 확인 — 우리 스크립트 칸 빈 곳 · 끊긴 곳 0, 빠진 스크립트 · 빠진 프리팹 0, `Monster.prefab` `enemyConfig` 연결, 해머 클립 키 0 · 0.1 · 0.15 · 0.3 = `SwingConfig`와 같음, 빌드 씬 `Dice` 하나. 플레이 모드 스모크(키보드 이벤트): 시작 십자 1 · 위 5 · 오른쪽 3 · 아래 2 · 왼쪽 4, 짝 UI 3줄, 적 3마리가 1.19~1.20m에서 멈춤, ↑ 스윙(면 5) 적중 · → 버퍼 스윙(면 3) · 이른 ↓ 버림(3-1 #19), 카메라 데드존(플레이어 x 10.12 → 카메라 x 6.12), 적 30마리 2초 평균 3.0ms · 최악 7.9ms(에디터). 찾은 것: 붙은 적 3마리 중 1마리만 맞음(적 중심 판정 · 적끼리 밀려 ±50.5°, 5-2 열린 질문), 캐릭터 변형 프리팹에 안 쓰는 Synty 캐릭터 18~19개가 꺼진 채 들어 있음(적 30마리 = 꺼진 스킨 메시 540개, 그리는 비용은 없고 메모리만), `UI_Pair` 필드 이름 `Pair_1~3`이 다른 코드와 다르게 대문자 · 밑줄이고 클래스 설명 주석 없음 |
| 2026-12-11 | — | **결정 반영**(5-1, 사용자 답): ① **붙은 적 판정** — `PlayerSwing.FindHitEnemies`가 적 몸이 부채꼴에 걸치면 맞게(사거리 + `Enemy.Radius`, 각도 반각 + `asin(반경 / 거리)`), `Enemy.Radius` 추가. ② **대시 적 통과** — 레이어 6 `Enemy` 추가 · `Monster.prefab` 루트만 `Enemy`, `PlayerController.dashPassLayers`(씬에서 `Enemy`)를 대시 동안 `characterController.excludeLayers`로, 끝나면 되돌리고 겹친 적에게서 밀려남(`PushOutOfDashPassLayers`). ③ `UI_Pair` 칸 이름 `pair1Text` ~ `pair3Text` + 설명 주석(`FormerlySerializedAs`). ④ 꺼진 Synty 캐릭터 정리는 안 함, 커밋 안 함. 씬 저장 주의: Synty가 없을 때 열린 씬을 그대로 저장하니 Synty 프리팹 인스턴스의 Transform 번호가 새로 매겨져서(diff 247줄) 되돌리고, 씬을 디스크에서 다시 연 뒤 두 칸만 바꿔 저장(diff 9줄). 확인: 컴파일 오류 0, 플레이 모드 — 붙은 적 3마리(−50.6° · 0° · +50.6°) 모두 맞음, 멈춘 적 2.6m · 0° 맞음 / 2.8m 헛스윙 / 1.5m · 60° 맞음 / 70° · 180° 헛스윙, 2.5m 앞 적을 지나 3.5m 대시(끝나고 `excludeLayers` 0), 적과 겹쳐 끝나면 거리 1.00으로 밀려남(중심이 같으면 대시 방향으로), 레일 x 11.42에서 막힘. 기획서 3-2(대시 통과) · 3-4(판정) · 4-1 표 수정 |
| 2026-12-11 | — | 검수(문서 ↔ 프로젝트 대조 · 코드 효율 분석, 코드 변경 없음): 이 문서만 6곳 고침 — 1절 적 칸 "레이어 없음" → `Enemy` 레이어 있음, 2-1 `UpdateMove` 순서에서 모델 회전 뺌(`RotateBody`), 3-2 머리 "아직 확인 안 한 것"을 12-11 확인 결과로, 4-1 #12에 적 통과 추가, 6절 부채꼴 메모(편집 중 바로 반영된다던 것은 `OnValidate`가 `37c3a21`에서 빠져 틀림 → 플레이해야 반영, 판정은 적 반경만큼 넓음), 6절 플레이 테스트 메모(`editor.playmode start`가 Run In Background를 저절로 켬). 코드 분석에서 나온 개선 후보 6개는 바로 아래 줄에서 반영. 4-1 #9 부채꼴 진한 금색은 판정과 같은 함수로 만들어야 표시 · 판정이 맞음 |
| 2026-12-11 | — | **코드 개선**(위 검수의 후보 6개, 동작은 그대로): `PlayerSwing` — 판정을 `OverlapSphereNonAlloc`(버퍼 64칸) + `hitLayers`(`Enemy`) + `TryGetComponent`로(매 프레임 배열 할당 · 레일 · 플레이어 거르기 없앰), `Swing(dir, facing)`으로 휘두를 방향을 넘겨받아 `PlayerController` 참조 삭제, 재생 전에 `hammerAnimator.speed = hammerSwingClip.length / SwingDuration`(클립 전체 길이 자동 맞춤). `PlayerController` — 입력 기준값을 상수 `InputDeadZone`으로, `SnapTo8Directions`가 바닥 방향(`Vector3`)을 돌려줘서 이동 · 대시의 `ToFloorDirection(SnapTo8Directions(...))` 중복 없앰. `PlayerDice` · `PairTracker` — `?.Invoke`. `AimPreview` — `_Angle`을 `MaterialPropertyBlock`으로(재질 사본 없음). 씬: `PlayerSwing`의 `hitLayers` = `Enemy`, `hammerSwingClip` = `Anim_HammerSwing` 연결(씬 diff는 그 3줄만). 다시 테스트: 판정 · 대시 · 밀어내기 · 레일(hit_dash) · 십자 · 짝 UI · 버퍼 · 카메라 · 적 30마리(평균 2.9ms) 모두 이전과 같음, 후딜을 0.45로 바꾸면 해머 재생 속도 0.5 · 0.55초에 아직 `Swing` · 0.8초에 `Idle`(되돌림 확인). 커밋 안 함 |
