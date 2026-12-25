# VR Planetarium improvements

Updated on 25 December 2026. This report covers `main` through `55197ff` and the work in progress on `maintenance/phase-3`. The project targets Meta Quest 3S with Unity 6000.7.1f1.

**Keep the 2048 Android star map, HDR and Bloom.** The smaller star map saved about 390 MiB of graphics memory on Quest. Both effects were needed for the intended glow around the Sun.

**Phase 3 is in progress.** The scene event fix and corrected class name are ready for verification. The [six Play mode tests](README.md#run-the-play-mode-tests) are ready to run. Physics profiling and changes to object discovery are deferred. The [Quest label checks](#label-changes-and-remaining-checks) remain open.

## Phase 1 — Quest performance

| Area | Progress | Decision |
| --- | --- | --- |
| [Star map](Assets/Pictures/starmap_2020_8k.exr.meta) | Completed in `ae41657` | Limit each Android cubemap face to 2048 pixels. Keep the original EXR, PC settings and uncompressed RGB24 format. |
| [Bloom](Assets/Scenes/SolarSystem/Global%20Volume%20Profile.asset) | Tested and restored | Keep the scene intensity at 1.2. The [pipeline profile](Assets/Settings/SampleSceneProfile.asset) also supplies Bloom at 0.25. Both were disabled for the test. |
| [Mobile HDR](Assets/Settings/Mobile_RPAsset.asset) | Tested and restored | Keep high dynamic range (HDR) enabled and render scale at 0.8. Disabling HDR weakened the glow even with Bloom enabled. |
| [Celestial labels](Assets/Scripts/CelestialLabel.cs) | Implemented in `845f7fe` | Editor checks passed. Headset checks and performance measurements are pending. |
| Ambient occlusion | Reviewed | Keep it on [PC](Assets/Settings/PC_Renderer.asset). The [Mobile renderer](Assets/Settings/Mobile_Renderer.asset) has no renderer features. OpenXR checks all configured pipelines, which explains the warning. See the [migration notes](UNITY_6_7_MIGRATION.md). |

### Quest measurements

Each run used a 72 Hz display and 60 one-second samples after the opening fade. The tester was asked to face the Sun with motion running and labels off. The logs do not verify the viewing direction or label state. All runs held the refresh target and reported zero stale frames during the measured minute.

| Android build | App GPU time | GPU use | CPU use | Graphics memory | App memory |
| --- | ---: | ---: | ---: | ---: | ---: |
| Original settings | 3.40 ms | 32.2% | 23.0% | 667 MiB | 941 MiB |
| 4096 limit | 3.41 ms | 32.2% | 20.4% | 667 MiB | 947 MiB |
| **2048, HDR and Bloom on** | **3.33 ms** | **31.6%** | **19.9%** | **277 MiB** | **561 MiB** |
| 2048, Bloom off, HDR on | 2.13 ms | 23.2% | 18.0% | 255 MiB | 545 MiB |
| 2048, Bloom on, HDR off | 3.18 ms | 30.7% | 20.6% | 310 MiB | 594 MiB |

GPU time and utilization are averages from Quest `VrApi` logs. Memory values are the final Android `dumpsys meminfo` readings. App memory uses proportional set size (PSS), which includes graphics memory. Do not add the two columns.

- **Star map.** Unity already imported six 4096 × 4096 faces. The 4096 limit changed nothing. At 2048, the uncompressed texture fell from 384 to 96 MiB in the build report. The test APK shrank from 274 to 121 MiB. The tester barely noticed a visual difference.
- **Bloom.** Turning it off saved about 1.20 ms of GPU time per frame, but removed the intended glow. Turning off HDR alone saved only 0.15 ms in this run.
- **Limits.** Each configuration had one short run. Small differences may vary between runs. These tests did not measure long sessions, heat, battery life or the later label changes.

### Label changes and remaining checks

The 17 labels previously looked up the main camera and rotated twice per visible frame. Each label now caches its canvas and camera, uses one rotation and stops updating when hidden with B. The [solar system scene](Assets/Scenes/SolarSystemScene.unity) no longer checks label canvases or text for pointer input. Menu buttons retain their input components.

Each label has an optional **Max Distance** in world units. Zero keeps all distances visible. Keep label owners active and assign the XR camera to every label canvas.

- [x] **Editor** — Verified all 17 labels, camera orientation, visibility, a distance-limit test, three pause and resume cycles, and return to the main menu.
- [x] **Android** — Built with zero errors and four warnings. Installed the APK on Quest and verified its file hash.
- [ ] **Quest** — The headset was asleep during the last check. Move around with labels on, check readability and the Sun's glow, then repeat pause and resume. Verify that B toggles exactly once per press and menu buttons still work.
- [ ] **Performance** — Compare builds `ae41657` and `845f7fe` with labels visible in both. Use the same view and 60-second window. Repeat with labels hidden. Record CPU and GPU time, memory and stale frames.

## Phase 2 — Simulation and reliability

Phase 2 is merged into `main`. The moon orbit and canvas fade fixes were tested earlier. [PR #4](https://github.com/AnthonyBataille/VRPlanetarium/pull/4) merged the pause, transition and input changes in `55197ff`.

### Moon orbits — Implemented in `142a93d`

Previously, a planet's spin also moved its moons because their orbit objects were children of the spinning planet. The [solar system scene](Assets/Scenes/SolarSystemScene.unity) now gives Earth, Mars, Jupiter and Saturn separate centers. Each center follows the planet's orbit around the Sun. The spinning planet and its moon orbits are siblings under that center.

### Canvas fades — Implemented in `e4fae6c`

The old quick fade could miss its stopping condition after a long frame. [FadeCanvas](Assets/Scripts/FadeCanvas.cs) now uses one routine for normal and quick fades. It measures elapsed time even when game time is paused, limits progress to the range 0–1 and sets the final opacity explicitly. Reversing a fade starts from the current opacity. A zero or negative duration finishes immediately.

The opening fade still starts fully opaque when the scene requests its first fade-out on a transparent canvas. The existing Unity event callbacks remain in place.

### Motion pause — Implemented in `2326332`

[AnimationManager](Assets/Scripts/AnimationManager.cs) collects rotations in `Awake` before it subscribes to the A button. It warns if the action is missing and routes each toggle through `SetPaused`.

### Menu pause — Implemented in `6807ec3`

[PauseMenuManager](Assets/Scripts/PauseMenuManager.cs) leaves action activation to the Input Action Manager. It subscribes in `OnEnable` and unsubscribes in `OnDisable`. Resume restores only the controls the menu disabled. It always restarts motion, even if A froze it before the menu opened.

### Scene transitions and input settings — Implemented in `41e0b90`

[Start](Assets/Scripts/MainMenuManager.cs) fades out the main menu. [Back to Main Menu](Assets/Scripts/PauseMenuManager.cs) fades the view to black. [SceneTransition](Assets/Scripts/SceneTransition.cs) waits for the 0.25-second fade, then calls `LoadSceneAsync`. It ignores repeated requests during the fade and loading.

The project-wide input reference in [EditorBuildSettings](ProjectSettings/EditorBuildSettings.asset) had no matching tracked asset. It was removed without checking it in Unity. The main menu still uses XR actions only. The solar system uses both XR and [Gameplay actions](Assets/Input/VRPlanetarium.inputactions).

## Phase 3 — Maintenance and follow-up

### Implemented on `maintenance/phase-3`

- **Scene events.** [OnSceneLoad](Assets/Scripts/OnSceneLoad.cs) subscribes in `OnEnable` and unsubscribes in `OnDisable`. It invokes `OnLoad` only when its own scene loads.
- **Serialized name.** The [solar system scene](Assets/Scenes/SolarSystemScene.unity) now identifies the component as `AnimationManager` instead of `PauseManager`. The script reference and `menuButtonAction` binding are unchanged.
- **Regression tests.** [PlanetariumTests](Assets/Tests/PlayMode/PlanetariumTests.cs) contains six Play mode tests covering label visibility and orientation, pause and resume, fade reversal while paused, moon orbit independence, repeated scene requests and scene events.

### Deferred work

- **Physics.** The scene contains 16 sphere colliders. Measure physics time while flying near moving bodies. Keep colliders needed for movement and pointing.
- **Object discovery.** [LabelManager](Assets/Scripts/LabelManager.cs) and AnimationManager search once at startup. If runtime spawning is added, register new objects and remove destroyed ones.
