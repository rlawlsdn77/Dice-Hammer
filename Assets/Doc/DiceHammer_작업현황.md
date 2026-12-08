# 🛠 Dice Hammer 작업 현황

> **목표 문서는 `DiceHammer_게임기획서.md`입니다.** 이 문서는 기획서 기준으로 지금 어디까지 왔는지, 다음에 무엇을 할지, 기획서와 어긋난 곳이 어디인지를 적습니다. 괄호 안의 `3-3` 같은 번호는 기획서 절 번호입니다.
>
> 기준 시점: 2026-12-08 · 커밋 `36508e4` + 정리 작업(3-1 해결된 것, 아직 커밋 전)
> 커밋 메시지가 아니라 **커밋별 실제 변경 파일과 현재 프로젝트(스크립트 · 씬 · 에셋 · 설정)를 직접 확인**해서 작성했습니다.
> 개발 시작 2026-12-03 (6주 예정) → 지금 1주차. **2주차(12/10~12/16) 플레이테스트(기획서 7)는 Unity 빌드로 합니다.**
> 코드 이름 · 폴더 구조는 **지금 프로젝트 코드가 기준**이고, 기획서도 그에 맞춰 고쳤습니다 (2026-12-08, 5-1 결정 사항).

---

# 1. 한눈에 보기

| 항목 | 지금 | 기획서 목표 |
|---|---|---|
| 엔진 · 렌더 | Unity 6000.3.15f1 · URP 17.3.0 (PC_RPAsset 사용) | Unity 6.3 LTS + URP (1) |
| 씬 | `Assets/Scenes/Dice.unity` 1개 (시험용, 빌드 목록에도 이것만 있음) | `Title` · `Arena` (5) |
| 카메라 | **원근**(FOV 60), 내려다보는 각 60° · 방위 0°, 위치 고정 (추적 없음) | 정사영 쿼터뷰 50° · 45°, 화면 세로 12m, 플레이어 추적 (3-2) |
| 핵심 루프 | WASD 이동 + 방향키로 주사위 굴리기 + 발밑 숫자 5칸 + 공격 범위 부채꼴 | 타격 → 웨이브 → 판 (2) |
| 전투 | 없음 (스윙 · 판정 · 피해 · 체력 없음) | 면 효과 6종 · 조합 8종 (3-4, 3-5) |
| 적 · 보스 | 씬에 캡슐 5개(`Monster_Ex`, 빈 `Enemy.cs`) + 빈 `Monster_Pool` 오브젝트. AI · 레이어 · 풀링 없음 | 적 4종 + 금테 엘리트 · 딜러 (3-7, 3-8) |
| 화면 HUD | UI Toolkit 시험용 `UI` 오브젝트(색 상자 4개)가 **꺼져 있음** | 램프 · 체력 · 게이지 등 (3-12) |

**MVP까지 진행도 (대략):** 십자 굴림 규칙 ✅(단위 테스트 포함) · 발밑 숫자 표시 ✅(색 · 아이콘 · 그리는 순서 제외) · 공격 범위 표시 ✅(적 감지 제외) · 플레이어 · 스윙 수치 SO ✅ · 나머지 MVP 항목(6) 대부분 시작 전.

---

# 2. 지금까지 만든 것

## 2-1. 스크립트

| 파일 | 하는 일 | 기획서 대응 | 상태 |
|---|---|---|---|
| `Scripts/DiceHammer.asmdef` | 게임 스크립트 어셈블리 (`Scripts/` 아래 전부). 참조: Input System · TextMesh Pro | — | ✅ 테스트 어셈블리가 게임 코드를 참조하려고 만듦 |
| `Scripts/Player/Dice.cs` | `DiceFaces`(가운데 · 오른쪽 · 위 3면만 저장, 반대 면 = 7 − 면) + `Dice.Roll(faces, dir)` 순수 함수 + 시작 면 `Dice.Start`(1 · 오른쪽 3 · 위 5) | `Dice` · `DiceFaces` (3-3) | ✅ 굴림 규칙 · 시작 면 기획서와 같음 (단위 테스트). `ShuffleTo`(차지)는 아직 없음 |
| `Scripts/Player/PlayerDice.cs` | 주사위 상태 보관(`Dice.Start`에서 시작), `Roll(dir)`에서 굴리고 `OnRolled` 이벤트 발생 | `PlayerDice` (3-3, 5) | ✅ 표시 코드는 `CrossNetView`로 옮김 |
| `Scripts/Player/CrossNetView.cs` | `OnRolled`를 구독해서 발밑 다섯 칸(TMP)에 숫자 표시. 켜질 때 시작 면을 한 번 그림 | `CrossNetView` (3-3) | 🟡 숫자만. 짝 색 · 아이콘 · 금색/은색 칸 · 튀어오름 · 그리는 순서 없음 |
| `Scripts/Player/PlayerController.cs` | WASD 이동(CharacterController, `PlayerConfig.moveSpeed`), 방향키 4개를 각각 버튼 액션으로 읽어 굴림, 굴림 간격 = `SwingConfig.baseSwingDuration`(0.32초), `Facing`(마지막 이동 방향) | `PlayerController` (3-1, 3-2) | 🟡 월드 축 기준 이동, 중력 없음. 스윙은 아직 없음 (굴림 간격만 스윙 시간으로) |
| `Scripts/Player/AimPreview.cs` | 바닥 부채꼴 Quad를 발밑에 두고 `Facing` 방향으로 돌림. 사거리 · 각도는 `player.swingConfig`(`hitRange` 2.2 · `hitAngle` 90)에서 읽어 Quad 크기 · 셰이더에 넘김 | `AimPreview` (3-4) | 🟡 적 감지(진한 금색), 자동 조준 없음 |
| `Scripts/SO/PlayerConfig.cs` + `PlayerConfig.asset` | 체력 · 피격 무적 · 이동 · 대시 · 카메라 · 십자 크기 수치 (기획서 값) | `PlayerConfig` (4-1, 5) | ✅ 데이터만. 대시 · 카메라 · 체력은 아직 쓰는 코드 없음 (`PlayerStat`을 대체) |
| `Scripts/SO/SwingConfig.cs` + `SwingConfig.asset` | 판정 · 스윙 시간 · 입력 버퍼 · 자동 조준 · 차지 · 환호 스윙 수치 (기획서 값) | `SwingConfig` (4-1, 5) | ✅ 데이터만. 지금 쓰는 값은 `hitRange` · `hitAngle` · `baseSwingDuration` |
| `Scripts/Relic.cs` | 빈 클래스 (`DefaultNamespace` 네임스페이스) | `Engrave` (3-9, 4-7) | ⬜ 자리만 있음. 쓰는 곳 없음 |
| `Scripts/Monster/Enemy.cs` | 빈 적 기본 클래스 (`Monster.cs`에서 이름 변경, GUID 유지) | `Enemy` (3-7, 5) | ⬜ 자리만 있음. 씬 캡슐 5개에 붙어 있음. 적 4종이 상속할 예정 |
| `Scripts/Monster/PoolManager.cs` | Unity 기본 템플릿 (빈 `Start`/`Update`) | `PoolManager` (5) | ⬜ 자리만 있음. **씬 어디에도 붙어 있지 않음** (`Monster_Pool`은 빈 오브젝트). 처음엔 공용 풀, 나중에 종류별 풀로 나눌 예정 |
| `Editor/AimPreviewCreator.cs` | Hierarchy 우클릭 → Dice Hammer → Aim Preview (공격 범위)로 부채꼴 Quad 생성 (콜라이더 제거, 머티리얼 연결, Player 연결) | — | ✅ |
| `Editor/DefaultFontSetup.cs` | NotoSansKR을 TMP 기본 폰트로 지정 (폰트 에셋이 없으면 자동 생성, 메뉴 Tools → Font) | 한국어 (1) | ✅ TMP Settings에 반영되어 있음 |
| `Tests/EditMode/DiceTests.cs` (+ `DiceHammer.Tests.EditMode.asmdef`) | 굴림 규칙 단위 테스트 4개: 시작 면, 도달 가능한 상태가 실제 주사위 24방향과 같음, 모든 상태 × 4방향에서 3-3 규칙 1~3, 방향 없음이면 그대로 | 3-3 | ✅ Test Runner(EditMode)에서 실행 |

## 2-2. 씬 `Dice.unity` 구성

| 오브젝트 | 내용 |
|---|---|
| `Env/Room` | Y축 45° 회전. `Plane`(40m × 40m, `Mat_Plane`, MeshCollider) + ProBuilder `Pipe` |
| `Env/Light` | Directional Light + Spot Light |
| `Player_Root/Player` | 캡슐 메시(`Mat_Player`) + CharacterController + `PlayerController`(`PlayerConfig` · `SwingConfig` 연결) + `PlayerDice` |
| `Player/DiceUI` | 발밑 숫자 5칸 + `CrossNetView`. `DiceQuad` ×5(`Mat_Dice`, 콜라이더 없음) + TextMeshPro 3D(`Center`·`Up`·`Right`·`Down`·`Left`). `DiceUI` 배율 0.533으로 칸 0.8m · 십자 전체 약 2.5m, 가운데 칸이 플레이어 발밑 정중앙. 십자 방향은 월드 축(↑ = +Z)에 맞춰져 있음 |
| `Player_Root/Aim` | `AimPreview` + `Mat_AimFan` (사거리 · 각도는 `SwingConfig`) |
| `Camera/Main Camera` | 원근 FOV 60, 부모 X 75° + 자식 X −15° = 내려다보는 각 60°, 방위 0°, 월드 위치 약 (0, 18, −7)에 고정 |
| `Monster_Ex` | 캡슐 5개 (`Monster` ~ `Monster (4)`, 기본 Lit 머티리얼, CapsuleCollider, `Enemy.cs`) |
| `Monster_Pool` | 빈 오브젝트 (컴포넌트 없음) |
| `UI` (꺼짐) | UIDocument → `Sample.uxml` + `Settings.asset`(PanelSettings, 기준 해상도 1200 × 800) |
| `Sound/Global Volume` | URP Volume (`SampleSceneProfile`) |

## 2-3. 에셋 · 설정

| 에셋 · 설정 | 내용 |
|---|---|
| `Assets/Assets/Shader/AimFan.shader` | `DiceHammer/AimFan`. URP 반투명(Transparent, ZWrite Off). Quad 위에 UV 극좌표로 부채꼴을 그림 (`_Color` · `_Angle` · `_FillAlpha` · `_EdgeAlpha` · `_EdgeWidth` · `_Softness`). 셰이더 기본색은 노란색 |
| `Assets/Assets/Material/` | `Mat_AimFan` · `Mat_Dice` · `Mat_Plane` · `Mat_Player`. `Mat_AimFan`은 셰이더 기본값(노란색, 채움 알파 0.25, 테두리 0.9 · 폭 0.035)으로 되돌림 |
| `Assets/Assets/UI/` | `Sample.uxml`(색 상자 4개 시험) · `Settings.asset`(PanelSettings) |
| `Assets/UI Toolkit/UnityThemes/UnityDefaultRuntimeTheme.tss` | 런타임 테마. 기본 폰트를 NotoSansKR로 지정 |
| `Assets/Fonts/` | `NotoSansKR-Regular.otf` + `NotoSansKR-Regular SDF.asset`(동적 아틀라스). TMP 기본 폰트로 지정됨 |
| `Assets/TextMesh Pro/` | TMP Essential Resources |
| `Assets/Assets/psx-casino-kit-demo/` | 임시 카지노 에셋. **Godot용 애드온**(`.gd` · `.tscn` · `.import`)이라 Unity에서는 PNG 텍스처만 쓸 수 있음. 지금 씬에서 쓰지 않음 |
| `InputSystem_Actions` | `Player` 맵: `Move`(WASD · 게임패드 스틱), `RollUp` · `RollRight` · `RollDown` · `RollLeft`(방향키 하나씩, Button 타입). 템플릿 기본 액션 `Look` · `Attack` · `Interact` · `Crouch` · `Jump`(Space) · `Previous` · `Next` · `Sprint`(Left Shift)가 그대로 남아 있음 |
| URP 렌더러 (`PC_Renderer`) | Renderer Feature는 SSAO 하나뿐. Render Objects 없음 |
| 레이어 · 태그 | 기본값 그대로 (추가한 레이어 · 태그 없음) |
| 패키지 | URP 17.3 · Input System 1.19 · uGUI 2.0(TMP 포함) · Test Framework 1.6 · ProBuilder 6.0.9 · AI Navigation · Timeline · Visual Scripting · HierarchyDecorator(GitHub) · **Entities 1.4.8 · Entities Graphics 1.4.21 · Unity Physics 1.4.7 (설치만 되어 있고 코드에서 안 씀)** |

## 2-4. 구현 방향 (정해짐 · 대부분 아직 프로젝트에 반영 안 됨)

아래는 앞으로 이렇게 만들기로 정한 방향입니다. "지금" 칸이 반영 상태입니다.

| 항목 | 방향 | 이유 | 지금 |
|---|---|---|---|
| 발밑 십자 전개도 `CrossNetView` | **월드 공간 오브젝트** (Quad/SpriteRenderer + TextMeshPro 3D) + Render Objects로 그리는 순서 제어. URP Decal · UI Toolkit · Canvas는 쓰지 않음 (2026-12-08 확정, 기획서 3-3 반영) | 십자를 캐릭터보다 나중에 그리고, 캐릭터 실루엣을 겹쳐 그리는 순서를 정해야 함 (3-3) | `DiceUI` + `CrossNetView`(숫자 표시, 칸 0.8m). 그리는 순서 제어는 없음 |
| 그리는 순서 | URP Renderer에 **Render Objects** 3개: ① `CrossNet` 레이어(깊이 테스트 Always) → ② `Player` 실루엣 → ③ `Telegraph`(적 공격 예고) | 3-3, 3-7 | Render Objects · 레이어 없음 |
| 십자 회전 | 플레이어 회전이 아니라 **카메라 방위(45°)**에 맞춰 고정, 위치만 따라감 | 방향키가 화면 기준이라 `↑` = 화면 위 칸 (3-1) | 지금은 카메라 방위 0° · 십자도 월드 축에 맞춰져 있어 서로는 맞음. 카메라를 45°로 바꿀 때 같이 돌려야 함 |
| 공격 범위 부채꼴 | Quad 1장 + 셰이더(극좌표). 바닥 + 0.02m, Transparent, ZWrite Off | 각도 · 사거리 조절이 쉽고, 대시 쿨다운 링 · 차지 링에 재사용 가능 (3-12) | ✅ 반영됨 |
| 화면 고정 HUD | **UI Toolkit** (램프 · 체력 · 게이지 · 면 정보 패널 · 화면 밖 표시 · 각인소 · 결과 · 설정). Canvas(UGUI)는 되도록 쓰지 않음 | 3-12 | 시험용 UXML만 있음 |
| 수치 위치 | 코드에 박지 않고 SO에서 읽음. **기획서대로 `PlayerConfig` · `SwingConfig` · `FaceData` ×6 등으로 나눔** (`PlayerStat`은 `PlayerConfig`로 대체) | 각인으로 수치가 바뀜 (4-7, 5) | `PlayerConfig` · `SwingConfig` ✅. `FaceData` ×6은 면 효과 작업 때 |
| 적 클래스 | `Enemy` 기본 클래스 + 적 4종이 상속 | 공통 상태 머신 · 피격 처리 공유 (3-7) | 빈 `Enemy.cs` |
| 오브젝트 풀 | `PoolManager`에 공용 풀을 먼저 만들고, 나중에 종류별 풀로 나눔 | 웨이브 스폰 · 이펙트 재사용 | 빈 `PoolManager.cs` |
| 폴더 구조 | 지금 구조 유지 (`Scripts/{Player, Monster, SO}`, `Assets/Assets/{Material, Shader, UI}`) | 기획서 5를 이 구조로 고침 | ✅ |

---

# 3. 기획서와 다른 곳 · 고칠 곳

## 3-1. 남은 것

| # | 지금 | 기획서 | 할 일 |
|---|---|---|---|
| 2 | 이동이 월드 축 기준 `(input.x, 0, input.y)` | **화면 기준** 이동 (3-1) | 입력을 카메라 Y 회전만큼 돌림. `Facing` · 부채꼴도 같이 맞춰짐 (카메라 작업과 같이) |
| 3 | 원근 카메라, 60° · 방위 0°, 고정 위치 | **정사영 쿼터뷰** 50° · 방위 45°, 화면 세로 약 12m, 플레이어 중심 추적 (3-2) | 카메라 설정 + 추적 스크립트 (`LateUpdate`). 수치는 `PlayerConfig`에 있음 |
| 4 | 방향키 = 주사위만 굴림. 굴림 간격 0.32초(`SwingConfig.baseSwingDuration`), 간격 안의 입력은 버림 | 방향키 = **그 면으로 즉시 스윙 1번**, 스윙 중 0.15초 버퍼 (3-1) | `PlayerSwing` (스윙 단계 · 입력 버퍼 · 스윙 중 이동 30%) |
| 7 | `FaceData` ×6 없음 | 면마다 피해 · 효과 수치 (4-2, 5) | 면 효과 작업 때 |
| 8 | `Dice`에 `ShuffleTo`(차지 스윙 십자 섞기)가 없음 | 기획서 3-3 코드 | 차지 스윙 작업 때 추가 (테스트 함께) |
| 15 | 중력 없음 (Y 이동 없음) | — | 아레나가 평면이면 그대로 둬도 됨. 높이 차이가 생기면 추가 |
| 16 | 입력 템플릿 액션 `Jump`(Space) · `Sprint`(Left Shift) 등이 남아 있음 | `Space` = 대시, `Shift` + 방향키 = 차지 (3-1) | 대시 · 차지 작업 때 액션 정리 (`Dash` · `Charge`) |
| 17 | 방향키를 같은 프레임에 둘 이상 누르면 위 → 오른쪽 → 아래 → 왼쪽 순서로 하나만 처리 | 동시에 누르면 나중에 누른 키 우선 (3-1) | 다른 프레임에 누르면 이미 나중 키가 처리됨. 같은 프레임 순서까지 필요하면 `PlayerSwing` 입력 버퍼에서 처리 |

## 3-2. 해결됨 (2026-12-08, 아직 커밋 전)

> 확인한 것: 배치 모드 컴파일 오류 없음, `DiceTests` 4개 통과. 아직 확인 안 한 것: 에디터에서 씬을 열어 컴포넌트 연결 · 십자 크기 · 부채꼴 색을 눈으로 보고, 플레이해서 방향키 굴림 확인.

| # | 내용 | 바꾼 것 |
|---|---|---|
| 1 | 시작 주사위가 `new(1, 2, 3)`이었음 | `Dice.Start = new(1, 3, 5)` 추가, `PlayerDice`가 여기서 시작 |
| 5 | 적 기본 클래스가 `Monster` | `Monster.cs` → `Enemy.cs` (`.meta` GUID 유지라 씬 캡슐 5개 연결 그대로) |
| 6 | `PlayerDice`가 TMP 텍스트를 직접 갱신, 첫 굴림 전 `C·U·R·D·L` 글자 표시 | `CrossNetView` 추가(`OnRolled` 구독, 켜질 때 시작 면 표시), 씬 `DiceUI`에 붙이고 TMP 5개 연결 |
| 7 | `PlayerStat` 하나 (체력 300/500 · 속도 10 · 쿨다운 1) | `PlayerConfig` · `SwingConfig` (기획서 값). `PlayerStat.cs/.asset`은 `PlayerConfig`로 이름 변경(GUID 유지). 이동 속도 10 → 6, 굴림 간격 1초 → 0.32초 |
| 9 | `!TryGetComponent(...)` | `TryGetComponent(...) == false` |
| 10 | 단위 테스트 없음 | `DiceHammer.asmdef` + `Tests/EditMode` 테스트 4개 |
| 11 | `Roll`이 2D Vector 합성(Value)이라 방향키를 누른 채 다른 방향키를 누르면 굴림이 안 됨, 동시 입력 시 `(1, 1)` | `RollUp` · `RollRight` · `RollDown` · `RollLeft` 버튼 액션 4개로 나누고 키마다 눌림을 읽음 |
| 12 | 십자 칸 1.5m, 전체 약 4.7m | `DiceUI` 배율 0.533 → 칸 0.8m, 가운데 칸을 발밑 정중앙으로 |
| 13 | `Mat_AimFan` 파란색, 채움 알파 0.78 | 셰이더 기본값(노란색 · 0.25)으로 |
| 14 | 플레이어 CapsuleCollider 중복, `DiceQuad` 5개 MeshCollider | 6개 모두 제거 |
| — | `AimPreview` 사거리 · 각도가 컴포넌트에 있음 | `SwingConfig.hitRange` · `hitAngle`에서 읽음 |

---

# 4. 앞으로 할 작업

기획서 7절에 따라 **2주차 플레이테스트(Go/No-Go)**에서 "십자 읽기 · 공격 방향 · 조합 · 난이도 · 대시 · 차지 입력"을 확인해야 하고, 이 테스트는 **Unity 빌드로** 합니다. 그래서 그것들을 확인할 수 있는 상태까지를 1단계로 잡습니다.

> ⚠️ **일정 주의:** 1단계는 작업 15개(2개 완료, 13개 남음)이고 남은 기간은 약 1주(12/16까지)입니다. 순서는 플레이테스트 항목에 필요한 순서로 놓았습니다. (제안 · 미확정) 밀리면 뒤쪽(차지 → 조합 램프 UI → 면 효과 일부)부터 2주차 테스트 범위에서 빼고, 기획서 7의 해당 항목은 3주차로 미룹니다.

## 4-1. 1단계: 손맛 확인용 최소 전투 (2주차 플레이테스트 대상)

| 순서 | 작업 | 기획서 | 메모 |
|---|---|---|---|
| 1 | ~~주사위 정리: 시작 면 수정, 단위 테스트~~ | 3-3 | ✅ 2026-12-08 |
| 2 | ~~씬 정리: 콜라이더 제거, `Mat_AimFan` 색 되돌리기~~ | — | ✅ 2026-12-08 |
| 3 | 카메라: 정사영 50° · 45°, 화면 세로 12m, 플레이어 추적 (`LateUpdate`) | 3-2 | |
| 4 | 화면 기준 이동 + `Facing` 8방향 | 3-1, 3-4 | 카메라와 같이 |
| 5 | **`CrossNetView`**: 다섯 칸(받침 · 짝 색 · 아이콘 · 숫자 · 테두리), 카메라 방위로 고정, 가운데 칸 0.15초 튀어오름 | 3-3 | 🟡 숫자 표시 · 칸 0.8m · `OnRolled` 구독은 됨. 짝 색: 1·6 빨강, 2·5 주황, 3·4 파랑 |
| 6 | Render Objects 순서 설정 (`CrossNet` → `Player` 실루엣 → `Telegraph`) + 레이어 추가 | 3-3, 3-7 | |
| 7 | **`PlayerSwing`**: 방향키 → 그 면으로 스윙, 선딜 0.08 · 판정 0.06 · 후딜 0.18, 스윙 중 이동 30%, 입력 버퍼 0.15초, 헛스윙도 굴림 | 3-1, 3-4, 4-1 | SO 분리(`PlayerConfig` · `SwingConfig`)와 방향키 입력 정리는 ✅. `PlayerController`의 임시 굴림 간격을 스윙으로 대체 |
| 8 | `Enemy` 레이어 + **자동 조준** (`AimAssist` 순수 함수: ±70°, 사거리 안 적 우선 · 없으면 사거리 + 0.8m) | 3-4, 4-1 | `AimPreview`와 `PlayerSwing`이 같은 함수를 씀 |
| 9 | 부채꼴 판정(90°, 2.2m) + 피해 + 부채꼴 진한 금색 | 3-4 | `MaterialPropertyBlock`으로 `_Color` 변경 |
| 10 | 적 1종 **칩 경비원** `ChipGuard : Enemy` (걸어와서 곤봉, 예고 0.5초) + `Enemy` 기본 클래스(상태 머신) | 3-7, 4-3 | `Enemy.cs`(빈 클래스, 씬 캡슐에 붙어 있음)를 채움. `PoolManager` 공용 풀은 웨이브(2단계) 때 구현 |
| 11 | **면 효과 6종** `FaceEffectRunner` + `FaceData` ×6 | 3-4, 4-2 | 수치는 4-2 |
| 12 | 대시 (`Space`, 3.5m · 0.2초 · 무적 0.15초 · 쿨다운 0.8초) | 3-2 | 입력 액션 정리(3-#16) |
| 13 | **조합** `PairTracker` (첫 사이클 합 7 짝) + 금색 · 은색 칸 + 위쪽 램프 3칸(UI Toolkit) | 3-5 | 단위 테스트 함께 |
| 14 | 차지 스윙 (`Shift` + 방향키 0.6초, 무작위 면 ×2, 십자 섞기 `Dice.ShuffleTo`) | 3-3, 3-6 | `ShuffleTo` 단위 테스트 함께 |
| 15 | 히트스톱 · 화면 흔들림 `HitFeel` 최소 버전 | 3-13 | 손맛 판단에 필요 |

## 4-2. 2단계: 한 판 구성

- 적 3종 추가: 카드 방패병 · 룰렛 굴리개 · 주사위 머리 경호원 + 금테 엘리트 (3-7)
- 웨이브 `WaveManager` · `WaveData` ×7, 스폰 예고, 칩 더미 (3-2, 4-4). `PoolManager` 공용 풀(적 · 이펙트 · 칩)을 여기서 구현하고, 나중에 종류별 풀로 나눔
- 아레나 '세븐스 핏' (지름 24m 팔각형, 레일, 스폰 지점 8곳) (3-2). 지금 `Room`/`Plane`은 임시
- 조합 효과 8종 `PairEffectRunner`, 잭팟 · 새 조합 추첨 · 8초 정산 (3-5)
- 관중 환호 게이지 · 환호 스윙 (3-6)
- 체력 · 피격 · 보호막, 왼쪽 아래 HUD (3-2, 3-12)
- 화면 밖 적 표시 `OffscreenIndicator` (3-2)

## 4-3. 3단계: 보스 · 메타 · 화면

- 보스 딜러 (사이클 · 약점 · 패턴 3개 · 2페이즈) (3-8, 4-5)
- 각인소 · 각인 9종 · 칩 경제 (3-9, 4-6, 4-7) ← `Relic.cs`를 `Engrave` 구조로 교체
- 점수 · 결과 화면 · 도장 · 저장 `SaveData` (3-10, 5)
- 타이틀 · 일시정지 · 설정 · 면 정보 패널(`Tab`) · 첫 판 조작 안내 (3-11, 3-12)

## 4-4. 컷라인 (일정이 밀리면 이 순서로 뺌, 기획서 6)

보스 2페이즈 → 조합 각인 3종 → 새 조합 추첨(합 7 짝 고정) → 첫 판 안내를 안내판 텍스트로 → 금테 엘리트

---

# 5. 정해야 할 것

## 5-1. 결정 사항 (2026-12-08)

| 질문 | 결정 | 반영 |
|---|---|---|
| 2주차 플레이테스트 방식 | **Unity 빌드** | 4절 1단계 범위 그대로, 일정 주의 추가 |
| 주사위 코드 이름 | **지금 코드 기준** (`Dice` · `DiceFaces` · `PlayerDice` · `Vector2Int` 방향) | 기획서 용어표 · 3-3 코드 · 5절 수정 (`JudgeDie` · `RollDirection` 삭제) |
| 적 클래스 구조 | **`Enemy` 기본 클래스 + 적 4종 상속** | 기획서 용어표 · 5절 수정 (`EnemyBase` → `Enemy`) |
| `PoolManager` 역할 | **공용 풀로 시작 → 나중에 종류별 풀로 분리** | 기획서 5절에 추가 |
| 폴더 구조 | **지금 구조 유지** | 기획서 5절 폴더 트리를 지금 구조로 수정 |
| 스탯 SO | **기획서대로 분리** (`PlayerConfig` · `SwingConfig` · `FaceData` ×6 …) | 3-#7, 4절 7번 |
| 발밑 십자 그리는 방식 | **월드 공간 오브젝트 + Render Objects** | 기획서 3-3 · 5절 수정 ("데칼" 표현 삭제) |
| `Mat_AimFan` 파란색 | **시험용. 노란색으로 되돌림** | 3-#13, 4절 2번 |

## 5-2. 열린 질문

| 질문 | 선택지 | 메모 |
|---|---|---|
| ECS(Entities) 사용 여부 | Entities · Entities Graphics · Unity Physics 제거 / 일부만 사용 / 유지 | **미정.** 지금 코드는 전부 MonoBehaviour + ScriptableObject이고 Entities를 쓰는 곳이 없음 (예전 `PlayerStat` 주석에 "IComponentData냐 SO냐 미정"이라고 적혀 있었음). 안 쓰기로 하면 빼야 컴파일 · 에디터가 가벼워짐 |
| 십자 숫자 가독성 | 바닥에 눕힘 / 숫자만 카메라 쪽으로 약간 세움 | 50° 쿼터뷰에서 바닥 숫자가 세로로 약 0.77배 납작해짐. 2주차 "십자 읽기"에서 확인 |

## 5-3. 플레이테스트에서 확인할 것 (기획서 7에서 지금 작업과 관련된 것)

- 0.5초 안에 십자를 읽고 방향키를 고르는지, 칸당 약 45px 크기가 충분한지
- 자동 조준(±70°)이 의도한 적을 치는지
- 부채꼴이 십자를 가리지 않는지 (부채꼴은 십자 아래에 깔림)

---

# 6. 참고 메모

- **부채꼴 만들기:** Hierarchy 우클릭 → Dice Hammer → Aim Preview (공격 범위). 스케일이 있는 오브젝트의 자식으로 두지 않음 (크기가 틀어짐).
- **부채꼴 수치 바꾸기:** 사거리 · 각도는 `Scripts/SO/SwingConfig.asset`의 `hitRange` · `hitAngle`에서 (머티리얼의 `_Angle`은 덮어써짐). 플레이를 시작하면 적용되고, 에디터 화면에서 바로 보려면 `Aim` 오브젝트의 `AimPreview` 값을 아무거나 한 번 건드리면 됨. 색 · 테두리는 `Mat_AimFan`에서.
- **주사위 테스트 실행:** Window → General → Test Runner → EditMode → `DiceTests` 실행.
- **셰이더 디버그:** `AimFan.shader`의 `frag` 마지막 줄을 `return half4(r, r, r, 1);`처럼 바꾸면 중간값을 색으로 볼 수 있음.
- **TMP 기본 폰트 다시 지정:** 메뉴 Tools → Font → Set NotoSansKR as Default Font.
- **컴파일 오류 확인:** Unity Console 또는 `%LOCALAPPDATA%\Unity\Editor\Editor.log`의 `error CS`.
- **기획서가 참조하는 파일 중 저장소에 없는 것:** `DiceHammer_images/` 폴더(이미지 4개), `DiceHammer_1인개발제작기획.md`(일정 · 비용 · 시장 조사).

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
| 2026-12-08 | — | 작업현황 문서 검수: 커밋별 실제 변경 · 현재 씬 · 에셋 · 설정 기준으로 다시 작성 |
| 2026-12-08 | — | 결정 사항(5-1) 반영. 기획서 수정: 용어표 코드명, 3-3 코드 예시(`Dice` · `DiceFaces`), 십자 그리는 방식, 5절 폴더 · 스크립트 · enum (`JudgeDie` · `RollDirection` · `EnemyBase` · `_Project` 삭제) |
| 2026-12-08 | — | 정리 작업(3-2 해결됨): 시작 면, `CrossNetView` 분리, `PlayerConfig` · `SwingConfig`, `Monster` → `Enemy`, 방향키 버튼 액션 4개, 씬 콜라이더 6개 제거, 십자 칸 0.8m, 부채꼴 노란색, asmdef + 주사위 단위 테스트 |
