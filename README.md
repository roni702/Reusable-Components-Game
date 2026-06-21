# Crystal Depths

> Top-down 2D dungeon game gemaakt in Unity 6 met C# | Module Reusable Components — ROC van Twente

---

## Over de game

Crystal Depths is een top-down 2D dungeon game. De speler verkent een donkere dungeon, verzamelt **5 kristallen** en bereikt de uitgang om te winnen. Vijanden proberen dit te voorkomen.

**Uniek feature:** De speler kan tijdens het spelen wisselen tussen twee rollen via **Tab**:
- **Warrior** — melee aanval van dichtbij (BasicMovement + MeleeAttack)
- **Archer** — schiet projectielen van afstand (SwiftMovement + RangedAttack)

---

## Controls

| Toets | Actie |
|-------|-------|
| WASD | Bewegen |
| Linkermuisknop / Spatie | Aanvallen |
| Tab | Wisselen van rol (Warrior ↔ Archer) |

---

## Vijandtypes

| Type | Gedrag | Health |
|------|--------|--------|
| Melee Enemy | Loopt op speler af, slaat van dichtbij | BasicHealth |
| Ranged Enemy | Houdt afstand, schiet projectielen | ArmoredHealth |
| Shielded Enemy | Melee met extra pantser | ArmoredHealth |
| Turret | Staat stil, schiet snel | BasicHealth |

Alle vijanden gebruiken een **AI state machine** met drie staten: Patrol → Chase → Attack.

---

## Technische architectuur

### Interfaces (4 interfaces, elk 2 implementaties)

```
IHealth     → BasicHealth, ArmoredHealth
IMoveable   → BasicMovement, SwiftMovement
IAttack     → MeleeAttack, RangedAttack
IInput      → PlayerInput, AIModule
```

### Generics
```csharp
// Singleton<T> generieke basisklasse
public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    public static T Instance { get; private set; }
    protected virtual void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this as T;
    }
}

// GameManager erft over
public class GameManager : Singleton<GameManager> { ... }
```

### Events
```csharp
// Losse koppeling via C# events
GameManager.Instance.OnCrystalCollected += UpdateCrystalDisplay;
GameManager.Instance.OnGameEnd          += ShowEndPanel;
GameManager.Instance.OnRoleUpdate       += UpdateRoleDisplay;
```

### Component hergebruik
22+ unieke component-combinaties over 6 GameObjecttypes — ruim boven de eis van 20.

---

## Projectstructuur

```
Assets/Scripts/
├── Interfaces/      IHealth, IMoveable, IAttack, IInput
├── Health/          BasicHealth, ArmoredHealth
├── Movement/        BasicMovement, SwiftMovement
├── Attack/          MeleeAttack, RangedAttack, Projectile
├── Player/          PlayerInput
├── AI/              AIModule
├── Core/            GameManager, EntityController, PlayerController,
│                    EnemyController, Crystal, ExitDoor, CameraFollow,
│                    MainMenuManager
├── UI/              UIManager
├── Utilities/       Singleton, EntityAnimator, SpriteHelper
└── Editor/          GameSceneCreator, AnimationCreator
```

---

## Scene opzetten

1. Open Unity 6
2. Ga naar **Tools → Crystal Depths → Setup All Scenes**
3. Druk op Play in de GameScene

---

## Download

> ⬇️ [Windows .exe — link volgt]

---

## Technische specificaties

- **Engine:** Unity 6 (6000.4.3f1)
- **Taal:** C#
- **Platform:** Windows
- **Scripts:** 24 unieke C# scripts
- **Module:** Reusable Components — ROC van Twente
- **Docent:** Kenneth van Beek
