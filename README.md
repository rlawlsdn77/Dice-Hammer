# Dice Hammer
3D 고정 시점(50° 내려다봄) 웨이브 아레나 액션 로그라이트 

주사위가 박힌 해머로 적을 친다. 방향키로 휘두를 때마다 주사위가 그 방향으로 굴러 가운데 면이 바뀌고, **가운데 면 = 이번 타격의 효과**다. 두 번 전에 친 면과 이번 면이 짝이 맞으면 조합이 터진다.

## 개발 기간 : 2026.12.03 ~ ???
- 예상 개발 기간 : 6주  
- 실제 개발 기간 : ???

## 개발 환경
- 엔진 / 언어: Unity 6.3 LTS (6000.3.15f1), C#
- 렌더링 파이프라인: URP
- 타겟 플랫폼: PC (Windows)
- 형상 관리 / 협업: Git, GitHub
- 패키지 : Input System / TextMesh Pro / Hierarchy Decorator / Unity Pipeline(Unity CLI 연결)

## 시작하기
1. 저장소를 받고 Unity 6000.3.15f1로 엽니다.
2. **Synty 에셋을 넣습니다 (필수).** 씬 · 캐릭터 · 해머 · 아레나가 Synty **POLYGON Casino** · **POLYGON Generic**을 씁니다. 유료 에셋이라 저장소에 없습니다 (`Assets/External/`은 `.gitignore`).
   - Unity에 같은 계정으로 로그인 → `Window` → `Package Manager` → `My Assets` → POLYGON Casino · POLYGON Generic 둘 다 임포트 (기본 경로 `Assets/Synty/`로 들어옴)
   - Project 창에서 `Assets/Synty` 폴더를 `Assets/External/` 안으로 끌어 옮깁니다 (`Assets/External/Synty/PolygonCasino` · `PolygonGeneric`)
   - 또는 다른 PC의 `Assets/External/` 폴더와 `Assets/External.meta`를 Unity를 열기 **전에** 복사합니다
   - 없으면 씬 · 캐릭터 · 해머 · 아레나가 비거나 분홍색으로 보입니다
3. `Assets/Scenes/Dice.unity`를 열고 플레이합니다.

## 조작
| 키 | 하는 일 |
|---|---|
| `WASD` | 이동 |
| 방향키 `↑ → ↓ ←` | 그 방향으로 주사위를 굴리며 해머 휘두르기 (쿨다운 1초, 가까운 적 쪽으로 자동 조준) |
| `Space` | 대시 (3.5m, 쿨다운 0.8초, 시작 직후 잠깐 무적 · 적 통과) |
| `Enter` | 조작 안내 건너뛰기 · 판이 끝난 뒤 다시 시작 |
| `Esc` | 일시정지 / 계속 |
| `Q` (일시정지 중) | 게임 끄기 |
| `1` · `2` (일시정지 중) | 테스트 설정: 화면 세로 15m ↔ 12m · 스윙 쿨다운 1.0 ↔ 0.7초 |
| `F1` ~ `F4` (에디터 · 개발 빌드만) | 웨이브 넘기기 · 무적 · 환호 가득 · 바로 잭팟 |

## 지금 들어간 것 (프로토타입)
- **주사위 십자**: 플레이어 발밑에 가운데 + 위아래좌우 다섯 면의 숫자 · 색 · 아이콘. 지금 치면 조합이 되는 칸은 금색 테두리로 깜빡임
- **면 효과 6종**: 1 표식(받는 피해 +20%) · 2 연타 · 3 번개(근처 적에게 옮겨 감) · 4 보호막 · 5 넉백 · 6 폭발(앞쪽 원 범위). 오른쪽 위 표에 늘 보임
- **조합 램프 3칸**: 무작위로 뽑힌 짝 3개. 터지면 램프가 켜지고 효과(연쇄 폭발 · 벽꽝 · 감전 보호막) + SEVEN BREAK 배너. 3칸이 다 켜지면 **잭팟** (짝 새로 뽑기, 8초 잠금)
- **환호 게이지 · 피버 타임**: 처치 · 조합 · 잭팟으로 차고, 가득 차면 8초 동안 빠른 스윙 · 강한 해머
- **웨이브 6개**: 칩 경비원(곤봉 공격, 0.5초 예고 동안 빨강 깜빡임). 스폰 자리에 1초 예고 원. 웨이브를 클리어하면 체력 +10
- **손맛**: 히트스톱 · 맞은 적 번쩍임 · 피해 숫자(흰색 = 해머 직접, 노란색 = 번개 · 조합 등 파생, 표식이 붙으면 크게) · 적 쓰러짐 연출
- **화면**: 체력 · 보호막 · 대시 · 환호 바, 왼쪽 위 웨이브 · 남은 적, 첫 판 조작 안내 5단계, 결과 · 일시정지 화면
- 소리는 아직 없습니다

## 플레이테스트 도구
- **짧은 판**: 씬의 `Manager/RunManager` → `Run Data`를 `RunData_Short`(웨이브 1 · 3 · 5)로 바꿔 끼웁니다. 보통은 `RunData_Normal`(웨이브 6개)
- **플레이 기록**: 판이 끝날 때(클리어 · 쓰러짐 · Q로 끔) `%USERPROFILE%\AppData\LocalLow\jinwoo\Dice Hammer\playlog.csv`에 한 줄이 붙습니다. 웨이브별 시간 · 면 1~6을 친 수 · 조합 · 잭팟 · 피버 수 · 받은 피해 · 대시 수 · 테스트 설정 · 개발 키를 썼는지

## 만드는 방식
- **데이터와 로직을 나눕니다.** 수치 · 색 · 화면 글자는 `Assets/Data`의 ScriptableObject에 두고, 코드에는 규칙만 둡니다.
- **플레이 전에 할 수 있는 일은 플레이 전에 합니다.** 풀에 쓸 오브젝트 · 크기 · 고정 글자는 편집 중에 미리 만들어 씬에 저장합니다 (`Tools/Dice Hammer/Bake`, 플레이 시작 · 빌드 전에도 저절로 돎). 플레이 중에는 `Instantiate`하지 않습니다.
- 한글 폰트는 쓰는 글자만 담은 Static 아틀라스입니다. 새 글자를 쓰면 `Tools/Font/Fill Atlas with Used Characters (Static)` (빌드 전에도 저절로 채우고 콘솔에 알림).

## 폴더
| 경로 | 내용 |
|---|---|
| `Assets/Scripts` | `Camera` · `Common`(미리 굽기 도구) · `Dice` · `Enemy` · `Manager` · `Player` · `SO` · `UI` |
| `Assets/Data` | 수치 · 글자 ScriptableObject (면 · 조합 · 웨이브 · 판 · 화면 글자 · 연출) |
| `Assets/Editor` | 미리 굽기(`SceneBaker`) · 폰트 도구 |
| `Assets/External` | Synty 에셋 (저장소에 없음) |
| `Docs` | 문서 |

## 문서
- [게임 기획서](Docs/DiceHammer_게임기획서.md) — 목표 문서
- [작업 현황](Docs/DiceHammer_작업현황.md) — 지금 어디까지 왔는지 · 다음에 할 일 · 기획서와 다른 곳
- [변경 기록](Docs/DiceHammer_변경기록.md) — 날짜별로 바꾼 것

스크린샷은 첫 빌드 뒤에 넣습니다.
