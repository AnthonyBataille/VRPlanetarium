# VR Planetarium

Explore the solar system in VR on **Meta Quest 3S**. Fly around the Sun, eight planets and their moons. Show their names or freeze their motion to look more closely.

## Open the project

1. In Unity Hub, install **Unity 6000.7.1f1**. For Quest builds, include Android Build Support, Android SDK & NDK Tools and OpenJDK.
2. Install Git LFS. The project uses it for textures, models and audio. For a fresh checkout, run the following commands.

   ```sh
   git lfs install
   git clone https://github.com/AnthonyBataille/VRPlanetarium.git
   cd VRPlanetarium
   git lfs pull
   ```

3. In Unity Hub, add the folder containing `Assets`, `Packages` and `ProjectSettings`. Open it and wait for Unity to finish importing assets and resolving packages.
4. Open [MainMenu.unity](Assets/Scenes/MainMenu.unity) and enter Play mode with an XR device or the simulator. Select **Start** to enter the solar system.

### Try the simulator without a headset

Both scenes contain an inactive **XR Interaction Simulator**. Automatic startup is off. In Play mode, select the simulator in the Hierarchy and enable the checkbox beside its name in the Inspector. Focus the Game view and use the simulator's on-screen controls. Enable it again when the next scene loads. To test only the solar system, start Play mode in [SolarSystemScene.unity](Assets/Scenes/SolarSystemScene.unity).

## Run the Play mode tests

1. Save your scene and leave both XR simulators inactive.
2. Open **Window > General > Test Runner** and select **PlayMode**.
3. Expand **Planetarium.PlayMode.Tests**, select **PlanetariumTests** and click **Run Selected**.

The [six tests](Assets/Tests/PlayMode/PlanetariumTests.cs) load scenes automatically. Physical controller input and frame times still need [manual checks on Quest](#build-for-quest).

## Quest controls

| Control | Effect |
| --- | --- |
| Point and press the trigger | Select a menu button |
| Thumbsticks | Move and turn |
| Right A | Freeze or resume celestial motion while you keep moving |
| Right B | Show or hide all celestial labels |
| Left Menu | Open or close the pause menu |

The pause menu stops motion and disables movement, turning and the A/B shortcuts. **Resume** restarts motion even if you previously froze it with A. Choose **Back to Main Menu** to leave the scene.

## Build for Quest

1. Open **File > Build Profiles**, select Android and switch to that platform.
2. Check that the enabled scenes are `MainMenu` first and `SolarSystemScene` second. Keep both simulator objects inactive.
3. For crash reports, select **Public (Symbol_Table)** under **Debug Symbols**. Unity saves this setting locally on each build machine.
4. Choose **Build** to save an APK under `Builds/`, or connect a Quest with USB debugging enabled and choose **Build and Run**.

On the headset, select **Start**, listen for music, move and turn, then try A and B. Open the pause menu, resume and return to the main menu.

## Project files

| Location | Contents |
| --- | --- |
| [Assets/Scripts](Assets/Scripts) | Scene navigation, motion, labels, menu placement, fades and music |
| [VRPlanetarium.inputactions](Assets/Input/VRPlanetarium.inputactions) | Project controls in the `Gameplay` map |
| [XR Interaction Toolkit samples](Assets/Samples/XR%20Interaction%20Toolkit/3.7.0) | Customized XR controls, prefabs and simulator |
| [Assets/Settings](Assets/Settings) | Mobile and PC Universal Render Pipeline (URP) settings |
| [Packages/manifest.json](Packages/manifest.json) | Dependencies, including XR Interaction Toolkit, OpenXR and Meta OpenXR |

See the [Unity 6.7 migration notes](UNITY_6_7_MIGRATION.md) for sample changes, Android build warnings and previous test results.
