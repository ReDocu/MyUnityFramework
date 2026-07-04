# Architecture — asmdef 의존 그래프 & 핵심 모듈 UML

> 2026-07-04 소스 실측 기준. GitHub에서 Mermaid가 자동 렌더됩니다.

## 1. 모듈(asmdef) 의존 그래프

모든 화살표는 "참조한다" 방향. 규칙: **모든 모듈 → Core**, 순환 금지, 모듈 간 결합은 인터페이스 seam으로만.

```mermaid
graph BT
    subgraph Phase4
        ProcGen[Framework.ProcGen]
        ProcGenEd[Framework.ProcGen.Editor]
        DOTS[Framework.DOTS<br/>독립 리프 - Unity.Entities만 참조]
    end
    subgraph Phase3 [Phase 3 — 택틱스 · RTS · RPG]
        Grid[Framework.Grid<br/>무의존]
        Pathfinding[Framework.Pathfinding]
        Commands[Framework.Commands<br/>무의존]
        Conditions[Framework.Conditions<br/>무의존]
        Spawning[Framework.Spawning]
        Selection[Framework.Selection]
        Economy[Framework.Economy]
        BuildingPlacement[Framework.BuildingPlacement]
        Abilities[Framework.Abilities]
        Inventory[Framework.Inventory]
        Dialogue[Framework.Dialogue]
        DialogueUI[Framework.Dialogue.UI]
        DialogueEd[Framework.Dialogue.Editor]
    end
    subgraph Phase2 [Phase 2 — 전투 · 표현]
        Combat[Framework.Combat]
        Stats[Framework.Stats]
        Feedback[Framework.Feedback]
        Camera[Framework.Camera]
        UI[Framework.UI]
    end
    subgraph Phase1 [Phase 1 — 기반]
        Core[Framework.Core]
        Input[Framework.Input]
        Pooling[Framework.Pooling]
        Audio[Framework.Audio]
        Persistence[Framework.Persistence]
        SceneFlow[Framework.SceneFlow]
    end

    Input --> Core
    Pooling --> Core
    Audio --> Core
    Persistence --> Core
    SceneFlow --> Core

    Combat --> Core
    Combat --> Persistence
    Stats --> Core
    Stats --> Persistence
    Feedback --> Core
    Camera --> Core
    UI --> Core

    Pathfinding --> Core
    Pathfinding --> Grid
    Spawning --> Core
    Spawning --> Pooling
    Selection --> Core
    Economy --> Core
    BuildingPlacement --> Core
    BuildingPlacement --> Economy
    Abilities --> Core
    Abilities --> Combat
    Inventory --> Core
    Inventory --> Persistence
    Inventory --> UI
    Inventory --> Conditions
    Dialogue --> Core
    Dialogue --> Persistence
    Dialogue --> Conditions
    DialogueUI --> Dialogue
    DialogueUI --> UI
    DialogueEd --> Dialogue

    ProcGen --> Core
    ProcGen --> Grid
    ProcGen --> Pooling
    ProcGenEd --> ProcGen

    style Core fill:#2d6a4f,color:#fff
    style Grid fill:#40516c,color:#fff
    style Commands fill:#40516c,color:#fff
    style Conditions fill:#40516c,color:#fff
    style DOTS fill:#6c4051,color:#fff
```

**외부 패키지 의존** (그래프에서 생략):

| 모듈 | 외부 참조 |
|---|---|
| Input, BuildingPlacement | `Unity.InputSystem` |
| UI, Inventory, Dialogue.UI, BuildingPlacement | `UnityEngine.UI`, `Unity.TextMeshPro` |
| Combat, Stats, Dialogue, Inventory, Persistence | `Newtonsoft.Json` (precompiled) |
| DOTS | `Unity.Entities`, `Entities.Hybrid`, `Transforms`, `Collections`, `Burst`, `Mathematics` |
| Framework.Samples / Tests.* | 전 모듈 참조 (데모·테스트 하네스) |

## 2. Core — 싱글톤 · 이벤트 · FSM

```mermaid
classDiagram
    class SingletonBehaviour~T~ {
        <<abstract>>
        +Instance$ T
        +HasInstance$ bool
        #OnInstanceRegistered()
        #OnSingletonAwake()
    }
    class MonoSingleton~T~ { <<abstract>> 씬 스코프 }
    class PersistentSingleton~T~ { <<abstract>> DontDestroyOnLoad }
    SingletonBehaviour~T~ <|-- MonoSingleton~T~
    SingletonBehaviour~T~ <|-- PersistentSingleton~T~
    PersistentSingleton~T~ <|-- CoroutineRunner

    class IEvent { <<interface>> }
    class EventBus~T~ {
        <<static>>
        +Subscribe(Action~T~)$
        +Unsubscribe(Action~T~)$
        +Raise(T)$
        +Clear()$
    }
    EventBus~T~ ..> IEvent : T : IEvent
    EventBusRegistry ..> EventBus~T~ : ClearAllBuses

    class ServiceLocator {
        <<static>>
        +Register~T~(T)$
        +Get~T~()$ T
        +TryGet~T~(out T)$ bool
        +UnregisterIf~T~(T)$
    }

    class IState { <<interface>> +Enter() +Tick(float) +Exit() }
    class StateMachine { +ChangeState(IState) +Tick(float) }
    IState <|.. State
    IState <|.. State~TContext~
    StateMachine o-- IState : current
```

## 3. Combat ↔ Stats — 인터페이스 seam

`Health`는 상태+이벤트만 담당하고, 최대 체력은 `IMaxHealthProvider`로 Stats와 **간접** 연결됩니다 (Combat asmdef는 Stats를 모름).

```mermaid
classDiagram
    class IDamageable {
        <<interface>>
        +MaxHealth float
        +CurrentHealth float
        +IsDead bool
        +TakeDamage(in DamageInfo)
    }
    class IHealable { <<interface>> +Heal(float) }
    class IHittable { <<interface>> +TakeHit(in DamageInfo) }
    class IMaxHealthProvider { <<interface>> +GetMaxHealth() float }
    class ISaveable { <<interface>> +CaptureState() JToken +RestoreState(JToken) }

    class Health {
        +event OnDamaged
        +event OnHealed
        +event OnHealthChanged
        +event OnDied
        +Heal(float)
        +ResetHealth()
    }
    IDamageable <|.. Health
    IHealable <|.. Health
    ISaveable <|.. Health
    Health --> IMaxHealthProvider : GetComponent 지연 해석

    class DamageInfo {
        <<readonly struct>>
        +Direction(from, to, fallback)$ Vector3
        +FromTo(amount, source, origin, hitPoint, fallbackDir, knockback)$ DamageInfo
    }
    class DamageDealer { <<abstract>> #ApplyDamage(GameObject, Vector3) }
    DamageDealer <|-- MeleeDamageDealer
    DamageDealer ..> DamageInfo
    DamageDealer ..> IDamageable
    DamageDealer ..> IHittable

    class BaseStats { +GetStat(Stat) float }
    class StatsMaxHealthBridge { Samples 글루 }
    IMaxHealthProvider <|.. StatsMaxHealthBridge
    StatsMaxHealthBridge --> BaseStats
```

## 4. Abilities — SO 전략 파이프라인

`Ability`(SO)가 Targeting → Filter → Effect 전략(전부 SO)을 순차 실행. Combat과는 `IDamageable`/`IHealable` seam으로만 연결.

```mermaid
classDiagram
    class Ability { <<ScriptableObject>> +Use(AbilityData) }
    class AbilityUser { +TryUse(Ability) bool }
    AbilityUser --> Ability
    AbilityUser --> CooldownStore : 같은 GO
    AbilityUser --> IResourcePool : 같은 GO
    IResourcePool <|.. ResourcePool

    class TargetingStrategy { <<abstract SO>> }
    class FilterStrategy { <<abstract SO>> }
    class EffectStrategy { <<abstract SO>> }
    Ability o-- TargetingStrategy
    Ability o-- "0..*" FilterStrategy
    Ability o-- "1..*" EffectStrategy

    TargetingStrategy <|-- SelfTargeting
    TargetingStrategy <|-- DirectionalTargeting
    TargetingStrategy <|-- PointTargeting
    PointTargeting ..> IAbilityAimProvider : 조준 seam

    FilterStrategy <|-- TagFilter
    FilterStrategy <|-- DamageableFilter

    EffectStrategy <|-- DamageEffect
    EffectStrategy <|-- HealEffect
    EffectStrategy <|-- SpawnProjectileEffect
    EffectStrategy <|-- TriggerAnimationEffect
    EffectStrategy <|-- DelayCompositeEffect
    DamageEffect ..> IDamageable : Combat seam
    HealEffect ..> IHealable : Combat seam
    SpawnProjectileEffect ..> IAbilityProjectile
```

## 5. ProcGen.Dungeon — 스테이지 파이프라인 + 씬 어댑터 seam

순수 로직(파이프라인)과 씬 프레젠테이션(스포너)이 인터페이스로 분리되어 EditMode에서 완전 결정론 테스트 가능. 같은 시드 = 같은 던전.

```mermaid
classDiagram
    class DungeonBuilder { +Build() +BuildWithSeed(int) +LevelBuilt event }
    class LevelContext { +Seed +Random +Layout +Tiles }
    class LevelPipeline { +Add(IGenerationStage) +Run(LevelContext) }
    class IGenerationStage { <<interface>> +Process(LevelContext) }

    DungeonBuilder --> LevelPipeline
    DungeonBuilder --> LevelContext
    LevelPipeline o-- IGenerationStage
    IGenerationStage <|.. RoomLayoutStage
    IGenerationStage <|.. RasterizeStage
    IGenerationStage <|.. TileSpawnStage
    IGenerationStage <|.. DecorationStage
    RoomLayoutStage --> RoomLayoutGenerator : 방-복도 성장
    RasterizeStage ..> LevelRasterizer : 그래프→TileGrid

    class ITileSpawner { <<interface>> +SpawnTile(x, y, tileIndex) +Clear() }
    class IDecorationSpawner { <<interface>> +SpawnDecoration(prefab, gridCenter, yRot) +Clear() }
    TileSpawnStage ..> ITileSpawner : 씬 seam
    DecorationStage ..> IDecorationSpawner : 씬 seam

    class SceneSpawnerBase { <<abstract>> +Random +Scale +Clear() }
    SceneSpawnerBase <|-- TilesetTileSpawner
    SceneSpawnerBase <|-- PrefabDecorationSpawner
    ITileSpawner <|.. TilesetTileSpawner
    IDecorationSpawner <|.. PrefabDecorationSpawner

    class BaseDecoratorRule { <<abstract SO>> }
    BaseDecoratorRule <|-- PatternMatchingDecoratorRule
    BaseDecoratorRule <|-- AndDecoratorRule
    BaseDecoratorRule <|-- OrDecoratorRule
```

---

더 세밀한 타입별 시그니처는 각 모듈 소스의 XML `<summary>` 참조. IDE에서 대화형으로 보려면: Rider *Diagrams → Show Diagram* (`Ctrl+Alt+Shift+U`) — Unity가 생성한 `MainFramework.sln` 기준.
