# INFR 3110U Final Exam : Space Invaders Modernization

<img width="1617" height="835" alt="image" src="https://github.com/user-attachments/assets/b8ad9d72-7f91-45a0-9cdb-c369a4974c82" />


## Overview & Scene Building Choices
This project is a 2D Unity prototype of the 1978 arcade game **Space Invaders** built using Unity primitives and core game engine design patterns.

* **Visuals & Readability:** A black background gives a strong retro contrast against bright colored primitives. The player cannon is composed of two green rectangular primitives (base, turret) sitting above a green arcade ground line.
* **Enemy Differentiation:** Three distinct primitive shapes and colors represent the classic Space Invaders scoring rows: Purple Diamonds (`SquidAlien`, 30 pts), Cyan Hexagons (`CrabAlien`, 20 pts), and Green Circles (`OctopusAlien`, 10 pts).
* **Bunkers:** Four green destructible `Bunker` sit between the player and the alien formation, shrinking and darkening as they take shots from both sides.
* **Controls:** `A` / `D` or `Left` / `Right` Arrow keys to move, `Space` to fire, `Restart` button on Game Over.

---

## Design Patterns & Plugin Explanations

### 1. Singleton Pattern (`Singleton.cs`, `WaveManager.cs`, `PluginManager.cs`)
* **What it is:** A creational pattern ensuring only one instance of a class exists and providing a single global point of access across scenes.
* **How & Why:** A generic `Singleton<T>` template inheriting from `MonoBehaviour` (using `DontDestroyOnLoad` and duplicate destruction in `Awake`) is used in two places:
  1. `WaveManager` tracks the current wave number, high score, and difficulty scaling (formation speed and enemy fire rate) across waves and restarts.
  2. `PluginManager` acts as the single access point wrapping the native C++ DLL plugin so no other script needs direct `[DllImport]` calls.

### 2. Factory Pattern & OOP (`Alien.cs`, `SquidAlien.cs`, `CrabAlien.cs`, `OctopusAlien.cs`, `AlienFactory.cs`, `SquidFactory.cs`, `CrabFactory.cs`, `OctopusFactory.cs`)
* **What it is:** A creational pattern that abstracts object creation behind an interface/abstract creator so subclasses determine which concrete object to instantiate.
* **How & Why:** `Alien` is an abstract base class defining `basePoints` and an abstract `OnDestroyed()` method overridden polymorphically by `SquidAlien`, `CrabAlien`, and `OctopusAlien`. `FormationController` spawns each row through the abstract `AlienFactory.CreateAlien()` contract rather than hardcoding concrete prefabs or classes, making it easy to add new alien types without modifying formation logic.

```mermaid
classDiagram
    class Alien {
        <<abstract>>
        +int basePoints
        +bool IsAlive
        +OnDestroyed()*
    }
    Alien <|-- SquidAlien
    Alien <|-- CrabAlien
    Alien <|-- OctopusAlien

    class AlienFactory {
        <<abstract>>
        +CreateAlien(pos, parent)* Alien
    }
    AlienFactory <|-- SquidFactory
    AlienFactory <|-- CrabFactory
    AlienFactory <|-- OctopusFactory
    FormationController --> AlienFactory
```

### 3. Observer Pattern (`Subject.cs`, `Observer.cs`, `GameManager.cs`, `HUDController.cs`, `FormationController.cs`)
* **What it is:** A behavioral pattern establishing a one to many subscription mechanism where a `Subject` notifies attached `Observer` objects when events occur, keeping systems loosely coupled.
* **How & Why:** `GameManager` inherits from `Subject` and broadcasts events (`AlienDestroyed`, `WaveCleared`, `PlayerHit`, `StateChanged`) via `NotifyObservers()`. Both `HUDController` (updates score, lives, wave, and state display) and `FormationController` (recalculates formation bounds, accelerates speed, and checks for wave completion) inherit from `Observer`, attaching in `Start()` and detaching in `OnDisable()` to prevent memory leaks.

### 4. State Pattern (`IPlayerState.cs`, `PlayerActiveState.cs`, `PlayerDestroyedState.cs`, `PlayerRespawningState.cs`, `PlayerController.cs`)
* **What it is:** A behavioral pattern that encapsulates each state's behavior into its own class so an object cleanly changes its behavior when its internal state changes without large conditional chains.
* **How & Why:** `PlayerController` delegates its lifecycle to `PlayerStateContext` and three `IPlayerState` classes:
  * `PlayerActiveState`: Green cannon: movement and shooting enabled, vulnerable to enemy fire.
  * `PlayerDestroyedState`: Red cannon: controls disabled, deducts a life; transitions to respawning after 1 second (unless Game Over).
  * `PlayerRespawningState`: Cyan cannon: reset to center, brief invulnerability for 1.5 seconds before returning to `PlayerActiveState`.

### 5. Dirty Flag Pattern (`HUDController.cs`, `FormationController.cs`)
* **What it is:** An optimization pattern using a boolean flag to defer recalculations until underlying data actually changes.
* **How & Why:** Used in two places:
  1. `FormationController` maintains `_boundsDirty`. Instead of looping through every alien on every frame to find the formation's left, right, and bottom edges, it caches local edge offsets and only runs `RecalculateBounds()` when `_boundsDirty` is set by an `AlienDestroyed` notification.
  2. `HUDController` maintains `_isDirty`, rebuilding its display strings only when `Notify()` flags a state change rather than allocating new strings every frame.

### 6. Object Pooling (`ProjectilePool.cs`, `Projectile.cs`)
* **What it is:** An optimization pattern that pre-instantiates and reuses objects by activating and deactivating them instead of repeatedly calling `Instantiate()` and `Destroy()`, reducing memory allocation and garbage collection spikes.
* **How & Why:** A queue based `ProjectilePool` pre-warms 30 inactive `Projectile` objects at startup and serves both player lasers and alien lasers via `Get()`. When a projectile hits an alien, bunker, player, or leaves the screen bounds, `ReturnToPool()` deactivates and returns it via `Release()` for reuse.

### 7. Custom C++ x64 Plugin / DLL (`SpaceInvadersPlugin.dll`, `PluginManager.cs`)
* **What it is:** A dynamically linked native C++ shared library loaded by Unity at runtime via `[DllImport]` using `extern "C"` and `__declspec(dllexport)` to prevent C++ name mangling and maintain a stable C ABI.
* **How & Why:** Compiled in Visual Studio (`Release | x64`) and placed in `Assets/Plugins/`, `SpaceInvadersPlugin.dll` exports two gameplay calculations:
  1. `CalculateWaveScore(int basePoints, int waveNumber)` scales points awarded per alien based on the current wave.
  2. `CalculateFormationSpeed(float baseSpeed, int waveNumber, int aliveCount, int totalCount)` computes classic Space Invaders dynamic acceleration as fewer aliens remain and waves progress.

---

## Citations & References
* INFR 3110U Course Lectures & Slides (Fall 2026) — Marcus Vine:
  * Lecture 03: Singleton & Factory Design Patterns
  * Lecture 06: Command Pattern, Static vs. Dynamic Linkage, and Plugins/DLLs
  * Lecture 08: Observer & State Design Patterns
  * Lecture 09: Profiling, Dirty Flag, and Object Pooling
  * Week 10 Guest Lecture (Myles Cragg): Modular Library Design, `extern "C"`, and ABI
* Baron, D. (2021). *Game Development Patterns with Unity 2021* (2nd ed.). Packt Publishing (referenced in course slides for Unity Singleton, Observer, and State structure).
* Nystrom, R. (2014). *Game Programming Patterns* (`https://gameprogrammingpatterns.com/` — Dirty Flag & Object Pool concepts).
* Unity Technologies. *Unity Scripting Reference & Native Plugins Documentation* (`https://docs.unity3d.com/Manual/Plugins.html`).
