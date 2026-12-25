# VR Planetarium improvements

Reviewed on 25 December 2026 using Unity 6000.7.1f1 and Meta Quest 3S. This report covers `performance/quest-optimizations` through commit `845f7fe`.

**Keep the 2048 Android star map, HDR and Bloom.** The smaller star map saved about 390 MiB of graphics memory on Quest. Both effects were needed for the intended glow around the Sun.

**Next step** — Verify the updated labels on Quest. Then separate moon orbits from planet rotation.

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

### High priority — Separate moon orbits from planet rotation

In the [scene hierarchy](Assets/Scenes/SolarSystemScene.unity), Io's orbit is a child of Jupiter. [Rotation](Assets/Scripts/Rotation.cs) turns each object locally. Jupiter's spin therefore changes Io's orbit, and Io also inherits its orbit's rotation.

Give each planet a center that follows its orbit. Put the spinning planet mesh and each moon's orbit under that center as separate children. Keep labels and colliders attached to the appropriate body. Check the intended moon orientation separately.

**Acceptance check** — Change Jupiter's spin speed while keeping orbital speeds fixed. Io should follow the same path relative to Jupiter over the same time. Repeat for the other moons and verify that A freezes and resumes all motion.

### Medium priority — Fix fragile runtime behavior

| Issue | Recommended change | How to verify |
| --- | --- | --- |
| [Fades](Assets/Scripts/FadeCanvas.cs) stop based on opacity. A long frame can skip the stopping range during the 0.25-second quick fade. | Use elapsed time, clamp progress, start from the current opacity and set the final value explicitly. Treat zero duration as immediate. | Test two 0.2-second steps, a reversed fade and zero duration. Each fade must finish at exactly 0 or 1. |
| [Motion pause](Assets/Scripts/AnimationManager.cs) subscribes before the rotation list is initialized and assumes a valid input action. | Collect rotations in `Awake`, validate the action and route toggles through `SetPaused`. | Test an early pause and a missing action. Check for clear diagnostics and no exceptions. |
| [Menu pause](Assets/Scripts/PauseMenuManager.cs) enables and disables an action also managed by the Input Action Manager. Resume enables every assigned control. | Let the Input Action Manager own activation. Pair subscriptions in `OnEnable` and `OnDisable`. Restore prior control states while preserving the documented Resume behavior. | A freezes motion only. Menu blocks movement, turning and A/B. Resume restarts motion even after A. Repeat several times. |
| [Start](Assets/Scripts/MainMenuManager.cs) and [Back to Main Menu](Assets/Scripts/PauseMenuManager.cs) load scenes synchronously. The baseline showed a brief drop to 64 FPS during loading. | Test `LoadSceneAsync` with a transition and block repeated requests while loading. | Compare transition frame times on Quest and press Start twice quickly. Only one transition should run. |
| The project-wide input reference in [EditorBuildSettings](ProjectSettings/EditorBuildSettings.asset) has no matching tracked asset. Scene actions worked in testing. | Verify the reference in Unity before clearing or reassigning it. Preserve the scene-specific [Gameplay actions](Assets/Input/VRPlanetarium.inputactions) and XR bindings. | Check both scenes against the [README controls](README.md#quest-controls). |

## Phase 3 — Maintenance and follow-up

These are lower priority. Profile or reproduce each issue before changing working behavior.

- **Physics.** The scene contains 16 sphere colliders. Measure physics time while flying near moving bodies. Keep colliders needed for movement and pointing.
- **Object discovery.** [LabelManager](Assets/Scripts/LabelManager.cs) and AnimationManager search once at startup. If runtime spawning is added, register new objects and remove destroyed ones.
- **Scene events.** [OnSceneLoad](Assets/Scripts/OnSceneLoad.cs) listens until destruction. If disabled objects or additive scenes are introduced, limit callbacks to the intended scene and active lifetime.
- **Serialized names.** The scene still lists `PauseManager` for the working AnimationManager script. Inspect it in Unity. Preserve script references, UnityEvent callbacks and serialized fields such as `canvaObject` during cleanup.
- **Regression tests.** The label checks used a temporary Editor script. Add repeatable Play mode tests for labels, pause, transitions, fades and orbital independence. Keep both simulators inactive in saved scenes and follow the [Quest checklist](README.md#build-for-quest).
