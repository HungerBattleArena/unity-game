
```markdown
# 1. Project Overview

**Project Type:** 2D Action Game prototype built with Unity's Universal Render Pipeline (URP).

**Target Platforms:** Windows standalone (64-bit). 

**Core Features / Pillars:**
- Real-time 2D combat using player-controlled shooting and movement mechanics.
- Enemy spawning system with basic AI chase behaviour.
- Level-up animation effects using AnimatorController and sprite sheets.
- Tilemap-based grid world with dynamic environment rendering.
- Basic UI feedback system (health text display).

# 2. Gameplay Flow / User Loop

**Major States:**
1. Boot → SampleScene Initialization.
2. Gameplay → Player controls (movement, shooting, leveling, combat).
3. Result / Game Over → Currently handled from UI feedback (Health UI depletes to zero).

**Core Loop:**
The user starts the scene; Player character spawns, moves using the InputSystem actions (`Move`, `Look`, `Fire`), and engages enemies spawned by EnemySpawner. Enemies chase the player using `AIChase`. Player health decreases when hit, displayed dynamically in UI Canvas. Level-up animations play for XP gains.

**State Transitions:**
Menu → Gameplay → End (no explicit transition system; scene reload may be manual or through UI).

# 3. Architecture (Runtime + Editor)

**Runtime Systems:**
- **Player System:** `Player.cs`, `PlayerShoot.cs`, `PlayerRotation.cs`, and `PlayerStats.cs` form the runtime player loop: input handling, rotation alignment, shooting bullets, and stats management.
- **Enemy System:** `Enemy.cs` and `AIChase.cs` define enemy movement towards player targets; `EnemySpawn.cs` continuously spawns enemy prefabs at runtime.
- **Projectile System:** `Bullet.cs` defines physical behavior and collision damage.
- **UI System:** `HealthUI.cs` binds player health updates to canvas text fields.
- **Animation System:** LevelUp animation plays from `LevelUpEff.controller` with `LevelUp.anim` clip.

**Editor Tooling:**
URP profiles under `Settings/UniversalRP.asset` and `Renderer2D.asset` define render pipeline settings; `SceneTemplate` assets enable easy scene creation templates.

**Entry Points:**
- Entry scene: `SampleScene.unity`.
- Main gameplay initialization scripts attached to `Player` and `Enemy Spawner` GameObjects.

**Patterns & Communication:**
- Event-driven communication between `PlayerStats` and `HealthUI`.
- Prefab-driven instantiation for bullets and enemies.
- Uses UnityEvents and serialized references for inter-script linking.

# 4. Scene Overview & Responsibilities

**Scene List:**
1. `SampleScene.unity`: Primary gameplay environment.
2. `URP2DSceneTemplate.unity`: Template scene for lit 2D render setup.

**Loading Strategy:** Single-scene; the game does not use additive scene loading. All assets load in the main scene.

**Responsibilities:**
- `Main Camera`: player follow and rendering.
- `Grid / Tilemap`: manages ground tiles and map rendering.
- `Player`: Game logic and player control entry point.
- `Enemy Spawner`: Handles enemy waves.
- `UI Canvas`: Contains health and event system UI.

**Constraints:**
Do not open or modify template scenes (`URP2DSceneTemplate.unity`) directly; used only as a creation template. Persistent object configuration handled via prefabs and resources.

# 5. UI System

**Framework:** Unity UGUI (`com.unity.ugui`).

**Navigation:** Static single-screen layout—UI elements anchored to canvas space (no navigation stack).

**Binding Logic:**
`HealthUI` script binds to PlayerStats for dynamic health display. Uses TextMeshPro or legacy Text component for display.

**UI Style:**
Minimal functional design: plain health text overlay. Background and motion effects centered on gameplay feedback (LevelUpEff animation). Spacing and icons are flat and pixelated consistent with 2D art style.

# 6. Asset & Data Model

**Asset Style:** 2D stylized graphics using spritesheets. Game utilizes low-poly sprites for Player and Enemies with minimal shading; tilemap assets represent terrain design.

**Data Formats:** Internal Unity assets (ScriptableObjects, Prefabs); some data serialized within prefabs and `.asset` tiles.

**Asset Organization:**
- Sprites segregated into `Enemies`, `Map`, and `Player` folders.
- Animation assets under `Animation/` folder.
- Prefabs grouped logically under `Prefabas/`.
- Game logic scripts categorized by function (`Enemies`, `Player`, `UI`).

**Naming & Versioning Rules:**
Follow PascalCase naming for scripts and assets; prefabs use plain names. Tile assets are numbered (`Tilemap 1.asset`, etc.). Resource assets indicate their source folder explicitly (Player/Tilemap).

# 7. Project Structure (Repo & Folder Taxonomy)

**Folder Layout:**
```
Assets
├── Animation
├── Prefabas
├── Resources
├── Scenes
├── Scripts
├── Settings
├── Sprites
```

**Content Locations:**
- All core logic in `Scripts/`.
- Art and spritesheets in `Sprites/`.
- Game templates and render pipeline configuration in `Settings/`.
- Runtime prefabs and assets in `Resources/`.

**Scene & Prefab Notes:**
- Prefabs are instanced via scripts (`EnemySpawn`, `PlayerShoot`).
- Tiles and palettes used directly in `Grid` components.

**Conventions:**
Use explicit folder naming by domain (Player, Enemies, UI). Avoid arbitrary asset placement outside these subfolders.

# 8. Technical Dependencies

**Unity & Pipeline:**
- Unity Version: 6000.3.3f1
- Rendering Pipeline: Universal Render Pipeline (URP)

**Third-Party Packages:**
- `com.unity.inputsystem` for player input.
- `com.unity.2d.tilemap` for map management.
- `com.unity.ugui` for UI rendering.
- `com.unity.ai.assistant`, `com.unity.ai.generators` for AI integration tasks.

**External Services:** None explicitly configured. Multiplayer packages present (`com.unity.multiplayer.center`), possibly for future expansion.

# 9. Build & Deployment

**Build Steps:**
1. Open `SampleScene.unity`.
2. Ensure dependencies compiled.
3. Configure build settings: Platform = Windows, Target = x86_64.
4. Build Player via Editor Menu → File → Build Settings → Build.

**Supported Platforms:** Windows 64-bit.

**CI/CD:** Basic local deployment expected. No automated build pipeline defined.

**Environment Requirements:** No external credentials; standard Unity Editor with URP support required.

# 10. Style, Quality & Testing

**Code Style:**
- Classes follow PascalCase.
- Private fields use camelCase with _prefix if serialized.
- Methods grouped by responsibility (e.g., Update(), Start(), OnTriggerEnter()).

**Performance Guidelines:**
- Target 60 FPS.
- Limit active enemies to reduce CPU load.
- Use pooled bullets to prevent GC overhead.

**Testing Strategy:**
Manual PlayMode testing through SampleScene; automated testing enabled through `com.unity.test-framework`.

**Validation Rules:**
Ensure script references are assigned in prefabs; missing references may cause null exceptions in runtime.

# 11. Notes, Caveats & Gotchas

**Known Issues:**
- Health UI may not update if PlayerStats reference lost.
- EnemySpawner update loop must handle object pooling to avoid frame drops.

**Dependency Rules:**
If changing Player prefab, update associated `HealthUI` and `PlayerStats.cs` bindings.

**Deprecated Systems:** None listed yet; older scene templates may be replaced by URP configurations automatically.

**Platform Caveats:**
URP rendering performance may vary on low-end GPUs; lighting effects may need to be simplified.
```
