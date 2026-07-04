# MainFramework

Unity 6 재사용 게임플레이 프레임워크. 장르 공통 시스템(전투·인벤토리·대화·RTS·택틱스·절차 생성·DOTS)을 **24개 모듈 / 27개 asmdef**로 분리해, 필요한 모듈만 골라 참조할 수 있습니다.

> Unity **6000.4.8f1** · URP 17.4 · Input System 1.19 · Entities 6.4.0 · Newtonsoft JSON
> 테스트 **248개**(EditMode 190 + PlayMode 58) 전부 통과 · 컴파일 에러 0 · 경고 0 · 데모 씬 **9종**

## 설계 원칙

- **의존 방향 단일화** — 모든 모듈 → `Framework.Core`. 순환 금지, 모듈 간 결합은 인터페이스 seam으로만
- **하드 싱글톤·static event 금지** — `ServiceLocator` / `EventBus<T : IEvent>` / 제네릭 싱글톤으로 대체
- **로직은 상태+이벤트만** — 표현(VFX·사운드·UI)은 구독자가 담당
- **난수 주입 계약** — 로직 계층 난수는 전부 `System.Random` 주입: 같은 시드 = 같은 결과 (ProcGen·스폰·드랍·대화 분기까지 결정론 테스트 가능)
- **풀링 우선** — 재사용 객체의 콘텐츠 생성은 `Start()`가 아니라 `IPoolable.OnSpawned`/`OnPopulate`

## 모듈 구성

| Phase | 모듈 | 내용 |
|---|---|---|
| **1 기반** | Core · Input · Pooling · Audio · Persistence · SceneFlow | ServiceLocator, EventBus, FSM, 싱글톤, SO 입력 추상화, 오브젝트 풀, SO 오디오, JSON 세이브(GUID), 씬 전환+포털 |
| **2 전투·표현** | Combat · Stats · Feedback · Camera · UI | Health(IDamageable/IHealable), DamageInfo, 레벨·모디파이어 스탯, Flash/Knockback/HitStop, Perlin 스크린셰이크, MVP·드래그드롭 |
| **3 택틱스·RTS·RPG** | Grid · Pathfinding · Commands · Spawning · Selection · Economy · BuildingPlacement · Conditions · Abilities · Inventory · Dialogue | 제네릭 그리드(사각/헥스), A*/BFS, 턴 시스템, 웨이브 스폰, 마퀴 선택, 자원 경제, 고스트 건물 배치, CNF 술어, SO 어빌리티 파이프라인, 슬롯 인벤토리+장비+드랍 테이블, 노드그래프 대화+퀘스트(+전용 에디터) |
| **4 절차 생성·ECS** | ProcGen(Dungeon/Streaming) · DOTS | 룸-그래프 던전 파이프라인(시드 결정론), 무한 러너 청크 스트리밍(풀 재사용), Entities 유틸(스레드 RNG·수명·이동) |

전체 asmdef 의존 그래프와 핵심 모듈 UML(클래스 다이어그램)은 **[docs/architecture.md](docs/architecture.md)** 에서 볼 수 있습니다.

## 데모 씬 (`Assets/_Framework/_Samples/Scenes/`)

| 씬 | 조합 |
|---|---|
| Phase1SystemsDemo | 기반 시스템 통합 |
| CombatFeelDemo | 타격감 스택 (플래시·넉백·셰이크·히트스톱) |
| TacticsDemo | 그리드 + 턴제 이동/공격 |
| RTSDemo | 마퀴 선택 + 자원 + 건물 배치 |
| RPGDemo | 어빌리티 + 인벤토리 + 대화/퀘스트 |
| ProcGenDungeonDemo | 시드 결정론 던전 (R 랜덤 / T 고정 시드) |
| RunnerDemo | 무한 러너 청크 스트리밍 |
| PortalDemoA/B | SO 입력 폰 + 씬 전환 포털 |
| DOTSCrowdDemo | 400 엔티티 wander + 하이브리드 렌더 |

## 시작하기

1. Unity **6000.4.8f1** 이상으로 프로젝트를 엽니다 (필요 패키지는 `Packages/manifest.json`이 자동 해석).
2. `Assets/_Framework/_Samples/Scenes/`의 데모 씬을 열고 Play — 각 조합의 배선 방법은 데모 씬이 살아있는 레퍼런스입니다.
3. 새 게임 코드는 필요한 `Framework.*` asmdef만 참조하면 됩니다 (전부 `Framework.Core` 기반).

테스트는 **Window ▸ General ▸ Test Runner**에서 EditMode/PlayMode 실행 (248개).

## 미포함 (의도적)

Networking(NGO+UGS — 보류) · Mobile 서비스 · Cinemachine · entities.graphics (스크린셰이크·하이브리드 렌더는 자체 구현 내장)

## 출처

`~50개 Unity 예제 코퍼스(주로 GameDev.tv 코스 실습 프로젝트)`에서 반복 구현되는 시스템을 분석해 **재설계·현대화**한 것입니다. 원본 코스 코드는 이 저장소에 포함되어 있지 않습니다. GameDev.tv의 훌륭한 강의들에 감사드립니다.

## License

TBD — 라이선스 파일 추가 예정.
