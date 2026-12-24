# Working on VR Planetarium

Use simple English and short sentences. Start with the result. Explain unfamiliar terms and report what you tested.

## Before editing

- Check `git status --short --branch` and preserve existing work. Read [README.md](README.md) for setup and [UNITY_6_7_MIGRATION.md](UNITY_6_7_MIGRATION.md) before changing XR, audio or rendering.
- Use the editor in `ProjectSettings/ProjectVersion.txt` (currently `6000.7.1f1`). The target is Meta Quest 3S on Android. Keep package upgrades separate from unrelated changes.
- Keep changes in the relevant source files under `Assets/`, `Packages/` and `ProjectSettings/`. Leave Unity caches, generated solutions and project files, logs and build output out of the diff.
- Use Unity to move or rename assets. Keep each asset and its `.meta` file together to preserve references. Check Git LFS status for new media covered by `.gitattributes`.

## Scripts and scenes

- Follow the existing C# style in `Assets/Scripts/`. Use four spaces, braces on separate lines and private `[SerializeField]` fields for new Inspector references. Match each MonoBehaviour file name to its class.
- Preserve serialized field names and UnityEvent callbacks. When renaming a field, use `FormerlySerializedAs` where needed. Check affected scenes and prefabs in the Inspector for missing references.
- Keep `MainMenu` first and `SolarSystemScene` second in `ProjectSettings/EditorBuildSettings.asset`. Scene names are used by `MainMenuManager.StartExploring` and the serialized `PauseMenuManager.mainMenuSceneName`.
- `AnimationManager` collects active objects with `Rotation` at startup. `LabelManager` finds `CelestialLabel` in `Awake`. Keep label owners active and hide their child canvases. Objects spawned later need explicit handling.
- Keep motion pause separate from menu pause. The menu also disables locomotion and input handlers. Check that opening and closing it repeatedly restores controls without duplicate callbacks.

## Input and rendering

Edit the `Gameplay` map in `Assets/Input/VRPlanetarium.inputactions`. Assign actions through serialized `InputActionReference` fields. Pair subscriptions in `OnEnable` with removals in `OnDisable`.

| Action | Scene field |
| --- | --- |
| `PauseMenu` | `PauseMenuManager.pauseAction` |
| `Pause` | `AnimationManager.menuButtonAction` |
| `ToggleLabel` | `LabelManager.toggleLabelsAction` |

The solar system's Input Action Manager enables both the project and XR Starter Assets actions. The main menu uses only XR actions. Preserve this setup when changing the rig.

- The XR Interaction Toolkit 3.7.0 samples are customized. Before reimporting, compare the hand and UI bindings, simulator shortcuts, generated wrapper and copied `Billboard.cs` with the migration notes. Preserve prefab overrides.
- Android uses Mobile quality. Keep PC ambient occlusion on the PC renderer. OpenXR can warn about it while scanning all pipelines. Check the active Android renderer before changing either profile.

## Verify the change

- For documentation, check paths, links and claims against the tracked files.
- For runtime changes, let Unity compile and check the Console. There is no project-specific automated test suite. Run the relevant Play mode checks in the README. Leave simulator objects inactive in saved scenes.
- For XR, audio or rendering changes, build Android when available and repeat the README checks on Quest. For music issues, look for `AmbientMusic` playback status in Android Logcat.
- Review `git status --short`, `git diff` and `git diff --check`. Look for unintended scene, prefab, package or settings changes. Report Editor, build and headset results separately. State which checks you could not run.
- Commit, push, merge, open issues or pull requests, or publish only when requested. Never force-push over existing work.
