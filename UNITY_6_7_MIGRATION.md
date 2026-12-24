# VR Planetarium migration from Unity 6.3 to 6.7

The project now uses Unity 6000.7.1f1 and XR Interaction Toolkit 3.7.0. The target headset is a Meta Quest 3S.

## Changes

| Area | Change and reason |
| --- | --- |
| Ambient music | Preload Mos 6581 in compressed form. Retry once if Play On Awake fails and log playback status. The owner confirmed music works on Quest after rebuilding. The exact cause of the original silence remains unknown. |
| Object searches | AnimationManager and LabelManager now use the parameterless FindObjectsByType method. Neither manager needs a specific order. |
| XR samples | Migrated Starter Assets and XR Interaction Simulator to the installed 3.7.0 samples. Both project scenes retain their existing prefab references and controller overrides. |
| Right Ray Interactor | Removed two disabled components whose scripts were missing, UIManager and HoverLabelDetector. Kept the ray settings and input bindings. |
| TextMesh Pro | Replaced the deprecated shader directive with enable_debug_symbols in TMP_SDF-Mobile.shader. |
| Android diagnostics | Selected Public (Symbol_Table) under Build Profiles → Android → Debug Symbols. This provides function names for crash reports. Unity stores this choice locally. Check it on each build machine. |

## Decisions

- Keep screen space ambient occlusion on PC. Android uses the Mobile quality level and Mobile_Renderer has no renderer features. The PC quality level excludes Android. The OpenXR check scans all configured render pipelines, so the PC feature can still trigger a Quest warning.
- Leave the three TextMesh Pro IL2CPP messages alone. They describe how Unity splits large generated C++ methods into separate files. Editing generated files would have no lasting effect.
- Keep the working music volume and one-shot playback. No new package dependencies were added for the warning fixes.

## Application input

Edit gameplay controls in the `Gameplay` map of `Assets/Input/VRPlanetarium.inputactions`. The solar system scene's Input Action Manager enables this asset alongside the XR Starter Assets input asset. The main menu only needs the XR asset. The gameplay scripts use serialized InputActionReference fields.

| Action | Controller button | Scene reference |
| --- | --- | --- |
| PauseMenu | Left menu | PauseMenuManager.pauseAction |
| Pause | Right primary (A) | AnimationManager.menuButtonAction |
| ToggleLabel | Right secondary (B) | LabelManager.toggleLabelsAction |

## XR sample customizations

The project uses the input asset in `Assets/Samples/XR Interaction Toolkit/3.7.0/Starter Assets`. Reimporting the stock samples can overwrite the following changes.

- Keep the existing XR bindings and generated C# wrapper. The stock 3.7.0 input asset differs in hand tracking and UI trigger bindings. Check those controls when upgrading. Gameplay actions belong only in the project-owned asset above.
- Keep the simulator's Thumb, Open and Fist shortcuts alongside Poke, Pinch and Grab. They use the XR Interaction Simulator hand controls asset. The old prefab referenced an XR Device Simulator asset that was absent from the project.
- The 3.7.0 Teleport UI Button prefab references `Billboard.cs` from the Hands Interaction Demo. Only that utility and its metadata were copied into Starter Assets so the demo prefabs can load without importing the full Hands Interaction Demo.

## Verification

Both changed C# assemblies compiled without warnings. Unity reported zero missing scripts on the Right Ray Interactor and loaded six simulator hand expressions plus Idle.

The XR sample migration retained all 296 original bindings across the four action assets. The controller prefabs retained their configuration, and all referenced prefab object IDs were present. Unity resolved the input references and found no missing scripts in the 55 imported prefabs.

The Android build succeeded with **0 errors and 4 warnings**, down from 57 entries in the supplied log. The remaining warnings are the PC ambient occlusion check and the three TextMesh Pro compilation messages described above. Unity generated a separate public symbols archive. The new APK has not been tested on the headset.

For a headset regression test, enter the solar system from the main menu, listen for music, point at the planets, toggle labels, pause and resume, then return to the menu. Check the simulator controls separately in Editor Play mode.
