# 🛠 Dice Hammer 작업 현황

> **목표 문서는 `DiceHammer_게임기획서.md`입니다.** 이 문서는 기획서 기준으로 지금 어디까지 왔는지, 다음에 무엇을 할지, 기획서와 어긋난 곳이 어디인지를 적습니다. 괄호 안의 `3-3` 같은 번호는 기획서 절 번호입니다.
>
> 기준 시점: 2026-12-07 · 커밋 `d1e00c8` (임시 카지노 에셋 위치 옮김 + Roll 로직 구현 (UI 포함) + 공격 범위)

---

# 1. 한눈에 보기

| 항목 | 지금 | 기획서 목표 |
|---|---|---|
| 엔진 · 렌더 | Unity 6000.3.15f1 · URP 17.3 | Unity 6.3 LTS + URP (1) |
| 씬 | `Assets/Scenes/Dice.unity` (시험용) | `Title` · `Arena` (5) |
| 핵심 루프 | 이동 + 방향키로 주사위 굴리기 + 발밑 숫자 표시 + 공격 범위 부채꼴 | 타격 → 웨이브 → 판 (2) |
| 전투 | 없음 (스윙·판정·피해 없음) | 면 효과 6종 · 조합 8종 (3-4, 3-5) |
| 적 · 보스 | 씬에 빈 `Monster` 오브젝트만 있음 | 적 4종 + 금테 엘리트 · 딜러 (3-7, 3-8) |
| 화면 HUD | UI Toolkit 테마·UXML 시험만 함 | 램프 · 체력 · 게이지 등 (3-12) |

**MVP까지 진행도 (대략):** 십자 굴림 규칙 ✅ · 공격 범위 표시 ✅(적 감지 제외) · 나머지 MVP 항목(6) 대부분 시작 전.

---

# 2. 지금까지 만든 것

## 2-1. 스크립트

| 파일 | 하는 일 | 기획서 대응 | 상태 |
|---|---|---|---|
| `Scripts/Dice.cs` | `DiceFaces`(가운데·오른쪽·위 3면만 저장, 반대 면 = 7 − 면) + `Dice.Roll(faces, dir)` 순수 함수 | `JudgeDie` (3-3) | ✅ 굴림 규칙은 기획서 3-3 규칙 2와 같음 (4방향 확인) |
| `Scripts/PlayerDice.cs` | 주사위 상태 보관, `Roll(dir)` 호출 시 굴리고 `OnRolled` 이벤트 발생, TMP 텍스트 5개에 숫자 표시 | `JudgeDie` 보관 + `CrossNetView` (3-3) | 🟡 표시가 주사위 상태 클래스 안에 섞여 있음 (4-1 참고) |
| `Scripts/PlayerController.cs` | WASD 이동(CharacterController), `Roll` 입력 + 쿨다운, **`Facing`(마지막 이동 방향)** | `PlayerController` (3-1, 3-2) | 🟡 이동이 월드 축 기준 (화면 기준 아님) |
| `Scripts/PlayerStat.cs` + `PlayerStat.asset` | 체력·속도·공격력·쿨다운·칩 등 임시 스탯 SO | `PlayerConfig` (5) | 🟡 임시. 기획서 SO 구조와 다름 |
| `Scripts/Relic.cs` | 빈 클래스 (`DefaultNamespace`) | `Engrave` (3-9, 4-7) | ⬜ 자리만 있음 |
| `Scripts/AimPreview.cs` | 바닥 부채꼴 Quad를 발밑에 붙이고 `Facing` 방향으로 돌림. 사거리 2.2m · 각도 90°를 이 컴포넌트가 정해 Quad 크기·셰이더에 넘김 | `AimPreview` (3-4) | 🟡 적 감지(진한 금색), 자동 조준 없음 |
| `Editor/AimPreviewCreator.cs` | Hierarchy 우클릭 → Dice Hammer → Aim Preview 로 부채꼴 Quad 생성 | — | ✅ |
| `Editor/DefaultFontSetup.cs` | NotoSansKR을 TMP 기본 폰트로 지정 | 한국어 (1) | ✅ |

## 2-2. 에셋 · 설정

| 에셋 | 내용 |
|---|---|
| `Assets/Assets/Shader/AimFan.shader` | URP 반투명 셰이더. Quad 위에 UV 극좌표로 부채꼴을 그림 (`_Color`·`_Angle`·`_FillAlpha`·`_EdgeAlpha`·`_EdgeWidth`·`_Softness`) |
| `Assets/Assets/Material/` | `Mat_AimFan` · `Mat_Dice` · `Mat_Plane` · `Mat_Player` |
| `Assets/Assets/UI/` | `Sample.uxml` · `Settings.asset` (UI Toolkit 시험) |
| `Assets/Assets/psx-casino-kit-demo/` | 임시 카지노 에셋 |
| `InputSystem_Actions` | `Move`(WASD) · `Roll`(↑↓←→) 액션 |
| 패키지 | URP · uGUI · TextMesh Pro · UI Toolkit · HierarchyDecorator |

## 2-3. 정해진 방식 (결정 사항)

| 항목 | 결정 | 이유 |
|---|---|---|
| 발밑 십자 전개도 `CrossNetView` | **월드 공간 오브젝트** (SpriteRenderer/Quad + TextMeshPro 3D). URP Decal · UI Toolkit · Canvas는 쓰지 않음 | 십자를 캐릭터보다 나중에 그리고 캐릭터 실루엣을 겹치는 순서 제어가 필요 (3-3) |
| 그리는 순서 | URP Renderer에 **Render Objects** 3개: ① `CrossNet` 레이어(깊이 테스트 Always) → ② `Player` 실루엣 → ③ `Telegraph`(적 공격 예고) | 3-3, 3-7 |
| 십자 회전 | 플레이어 회전이 아니라 **카메라 방위(45°)**에 맞춰 고정, 위치만 따라감 | 방향키가 화면 기준이라 `↑` = 화면 위 칸 (3-1) |
| 공격 범위 부채꼴 | Quad 1장 + 셰이더(극좌표). 바닥 + 0.02m, Transparent, ZWrite Off | 각도·사거리 조절이 쉽고, 대시 쿨다운 링·차지 링에 재사용 (3-12) |
| 화면 고정 HUD | **UI Toolkit** (램프 · 체력 · 게이지 · 면 정보 패널 · 화면 밖 표시 · 각인소 · 결과 · 설정). Canvas(UGUI)는 되도록 쓰지 않음 | 3-12 |
| 수치 위치 | 코드에 박지 않고 SO(`SwingConfig` 등)에서 읽음. 지금 `AimPreview`의 사거리·각도는 임시로 컴포넌트에 있음 | 각인으로 수치가 바뀜 (4-7, 5) |

---

# 3. 기획서와 다른 곳 (맞춰야 할 것)

| # | 지금 | 기획서 | 할 일 |
|---|---|---|---|
| 1 | 시작 주사위 `new(1, 2, 3)` → 가운데 1 · 오른쪽 2 · 위 3 | 가운데 1 · 위 5 · 오른쪽 3 · 아래 2 · 왼쪽 4 (3-3 규칙 5) | `new(1, 3, 5)`로 변경 |
| 2 | 이동이 월드 축 기준 `(input.x, 0, input.y)` | **화면 기준** 이동 (3-1) | 입력을 카메라 Y 회전만큼 돌림. `Facing`·부채꼴도 같이 맞춰짐 |
| 3 | 카메라 원근 (`orthographic: 0`) | **정사영 쿼터뷰** 높이 50° · 방위 45°, 화면 세로 약 12m, 플레이어 중심 (3-2) | 카메라 설정 + 추적 스크립트 |
| 4 | 방향키 입력 = 주사위만 굴림 + `AttackCoolDown` 쿨다운 | 방향키 = **그 면으로 즉시 스윙 1번**, 스윙 중 0.15초 버퍼 (3-1) | `PlayerSwing`에서 스윙 시간이 쿨다운 역할을 하게 바꿈 |
| 5 | 이름 `Dice` · `DiceFaces` · `Vector2Int dir` | `JudgeDie` · `RollDirection` enum (1 용어, 5) | 이름을 기획서에 맞출지 결정 (아래 5-1) |
| 6 | `PlayerDice`가 TMP 텍스트를 직접 갱신 | 표시는 `CrossNetView`가 `OnRolled`를 구독해서 담당 (5) | 표시 코드를 `CrossNetView`로 분리 |
| 7 | `PlayerStat` 하나에 스탯 모음 | `PlayerConfig` · `SwingConfig` · `FaceData` ×6 등 (5) | SO 나누기 |
| 8 | 폴더 `Assets/Scripts`, `Assets/Assets/...` | `Assets/_Project/{Data, Prefabs, Scenes, Scripts}` (5) | 폴더 구조 정리 시점 결정 |
| 9 | `PlayerController`의 `!TryGetComponent(...)` | 조건식 맨 앞에 `!` 쓰지 않음 (1 용어) | `TryGetComponent(...) == false`로 |
| 10 | 단위 테스트 없음 | 굴림 규칙·조합 단위 테스트를 먼저 만듦 (3-3) | Test Framework로 `Dice` 테스트 추가 |

---

# 4. 앞으로 할 작업

기획서 7절에 따라 **2주차 플레이테스트(Go/No-Go)**에서 "십자 읽기 · 공격 방향 · 조합 · 난이도 · 대시 · 차지 입력"을 확인해야 합니다. 그래서 그것들을 확인할 수 있는 상태까지를 1단계로 잡습니다.

## 4-1. 1단계: 손맛 확인용 최소 전투 (2주차 플레이테스트 대상)

| 순서 | 작업 | 기획서 | 메모 |
|---|---|---|---|
| 1 | 주사위 정리: 시작 면 수정(3-#1), 단위 테스트 (4방향 굴림 후 상+하 = 7, 좌+우 = 7, 네 칸에 가운데 없음) | 3-3 | 이름 결정(5-1)을 먼저 하면 좋음 |
| 2 | 카메라: 정사영 50°·45°, 화면 세로 12m, 플레이어 추적 (`LateUpdate`) | 3-2 | |
| 3 | 화면 기준 이동 + `Facing` 8방향 | 3-1, 3-4 | |
| 4 | **`CrossNetView`**: 다섯 칸(받침·짝 색·아이콘·숫자·테두리), 카메라 방위로 고정, 가운데 칸 0.15초 튀어오름 | 3-3 | 2-3의 결정대로. 짝 색: 1·6 빨강, 2·5 주황, 3·4 파랑 |
| 5 | Render Objects 순서 설정 (`CrossNet` → `Player` 실루엣 → `Telegraph`) + 레이어 추가 | 3-3, 3-7 | |
| 6 | **`SwingConfig` SO** + **`PlayerSwing`**: 방향키 → 그 면으로 스윙, 선딜 0.08 · 판정 0.06 · 후딜 0.18, 스윙 중 이동 30%, 입력 버퍼 0.15초, 헛스윙도 굴림 | 3-1, 3-4, 4-1 | 쿨다운 방식 제거 |
| 7 | `Enemy` 레이어 + **자동 조준** (`AimAssist` 순수 함수: ±70°, 사거리 + 적 반경 + 0.8m, 점수 = 거리 + 1.5 × 각도) | 3-4 | `AimPreview`와 `PlayerSwing`이 같은 함수를 씀 |
| 8 | 부채꼴 판정(90°, 2.2m) + 피해 + 부채꼴 진한 금색 | 3-4 | `MaterialPropertyBlock`으로 `_Color` 변경 |
| 9 | 적 1종 **칩 경비원** `ChipGuard` (걸어와서 곤봉, 예고 0.5초) + `EnemyBase` 상태 머신 | 3-7, 4-3 | |
| 10 | **면 효과 6종** `FaceEffectRunner` + `FaceData` ×6 | 3-4, 4-2 | 수치는 4-2 |
| 11 | 대시 (`Space`, 3.5m · 0.2초 · 무적 0.15초 · 쿨다운 0.8초) | 3-2 | |
| 12 | **조합** `PairTracker` (첫 사이클 합 7 짝) + 금색·은색 칸 + 위쪽 램프 3칸(UI Toolkit) | 3-5 | 단위 테스트 함께 |
| 13 | 차지 스윙 (`Shift` + 방향키 0.6초, 무작위 면 ×2, 십자 섞기 `ShuffleTo`) | 3-6 | |
| 14 | 히트스톱·화면 흔들림 `HitFeel` 최소 버전 | 3-13 | 손맛 판단에 필요 |

## 4-2. 2단계: 한 판 구성

- 적 3종 추가: 카드 방패병 · 룰렛 굴리개 · 주사위 머리 경호원 + 금테 엘리트 (3-7)
- 웨이브 `WaveManager` · `WaveData` ×7, 스폰 예고, 칩 더미 (3-2, 4-4)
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

## 5-1. 열린 질문

| 질문 | 선택지 | 메모 |
|---|---|---|
| 주사위 클래스 이름 | 기획서대로 `JudgeDie` + `RollDirection` / 지금 이름 유지 | 지금 `DiceFaces`(3면 저장)는 상+하 = 7이 구조로 보장되어 장점이 있음. 이름만 바꾸는 것도 가능 |
| 폴더 구조 정리 시점 | 지금 `_Project`로 옮김 / MVP 뒤에 | 늦을수록 옮길 파일이 많아짐 |
| 스탯 SO | `PlayerStat`을 `PlayerConfig`로 바꿈 / 유지하고 `SwingConfig`만 추가 | |
| 십자 숫자 가독성 | 바닥에 눕힘 / 숫자만 카메라 쪽으로 약간 세움 | 50° 쿼터뷰에서 바닥 숫자가 세로로 약 0.77배 납작해짐. 2주차 "십자 읽기"에서 확인 |

## 5-2. 플레이테스트에서 확인할 것 (기획서 7에서 지금 작업과 관련된 것)

- 0.5초 안에 십자를 읽고 방향키를 고르는지, 칸당 약 45px 크기가 충분한지
- 자동 조준(±70°)이 의도한 적을 치는지
- 부채꼴이 십자를 가리지 않는지 (부채꼴은 십자 아래에 깔림)

---

# 6. 참고 메모

- **부채꼴 만들기:** Hierarchy 우클릭 → Dice Hammer → Aim Preview (공격 범위). 스케일이 있는 오브젝트의 자식으로 두지 않음 (크기가 틀어짐).
- **부채꼴 수치 바꾸기:** 사거리·각도는 `AimPreview` 인스펙터에서 (머티리얼의 `_Angle`은 덮어써짐). 색·테두리는 `Mat_AimFan`에서.
- **셰이더 디버그:** `AimFan.shader`의 `frag` 마지막 줄을 `return half4(r, r, r, 1);`처럼 바꾸면 중간값을 색으로 볼 수 있음.
- **컴파일 오류 확인:** Unity Console 또는 `%LOCALAPPDATA%\Unity\Editor\Editor.log`의 `error CS`.

---

# 7. 변경 기록

| 날짜 | 커밋 | 내용 |
|---|---|---|
| 2026-12-07 | `d1e00c8` | 카지노 에셋 위치 이동, Roll 로직 + 발밑 숫자 UI, 공격 범위 부채꼴(`AimPreview` · `AimFan`) |
| 이전 | `98fc1c9` | 임시 카지노 에셋, UI Toolkit 시험 |
| 이전 | `e68de42` | HierarchyDecorator 세팅 |
| 이전 | `42e9811` | 패키지 설치, 초기 데이터 구조화 |
