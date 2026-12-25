using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class PlanetariumTests
{
    private const string SolarSystem = "SolarSystemScene";
    private const string MainMenu = "MainMenu";
    private float originalTimeScale;

    [SetUp]
    public void SetUp()
    {
        originalTimeScale = Time.timeScale;
        Time.timeScale = 1f;
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        Time.timeScale = originalTimeScale;
        var scene = SceneManager.GetActiveScene();
        if (scene.name == SolarSystem || scene.name == MainMenu)
        {
            SceneManager.SetActiveScene(SceneManager.CreateScene("Planetarium test cleanup"));
            yield return SceneManager.UnloadSceneAsync(scene);
        }
    }

    [UnityTest]
    public IEnumerator LabelsToggleTogetherAndKeepTheirOwnersActive()
    {
        yield return SceneManager.LoadSceneAsync(SolarSystem);
        var manager = SingleComponent("LabelManager");
        var labels = Components("CelestialLabel");
        Assert.That(labels, Has.Length.EqualTo(17));

        for (int presses = 0; presses <= 2; presses++)
        {
            if (presses > 0)
            {
                manager.SendMessage("ToggleLabels");
            }

            bool visible = presses == 1;
            foreach (var label in labels)
            {
                var canvas = Field<GameObject>(label, "canvaObject");
                Assert.That(label.gameObject.activeInHierarchy, Is.True, label.name);
                Assert.That(canvas.activeInHierarchy, Is.EqualTo(visible), label.name);
                Assert.That(label.enabled, Is.EqualTo(visible), label.name);
                if (visible)
                {
                    var camera = canvas.GetComponent<Canvas>().worldCamera;
                    var direction = canvas.transform.position - camera.transform.position;
                    Assert.That(Vector3.Angle(canvas.transform.forward, direction), Is.LessThan(0.1f), label.name);
                }
            }
        }
    }

    [UnityTest]
    public IEnumerator MenuRestoresControlsAndRestartsFrozenMotion()
    {
        yield return SceneManager.LoadSceneAsync(SolarSystem);
        var menu = SingleComponent("PauseMenuManager");
        var motion = SingleComponent("AnimationManager");
        var labels = SingleComponent("LabelManager");
        var move = Field<Behaviour>(menu, "continuousMoveProvider");
        var turn = Field<Behaviour>(menu, "continuousTurnProvider");
        var panel = Field<GameObject>(menu, "pauseMenuCanvas");
        var rotations = Components("Rotation");
        Assert.That(rotations, Is.Not.Empty);

        for (int cycle = 0; cycle < 3; cycle++)
        {
            bool turnEnabled = cycle != 1;
            turn.enabled = turnEnabled;
            motion.SendMessage("SetPaused", true);
            Assert.That(rotations.All(r => !r.enabled), Is.True);
            Assert.That(move.enabled, Is.True);
            Assert.That(panel.activeSelf, Is.False);

            menu.SendMessage("Pause");
            menu.SendMessage("Pause");
            Assert.That(panel.activeInHierarchy, Is.True);
            Assert.That(new[] { move, turn, labels, motion }.All(c => !c.enabled), Is.True);

            menu.SendMessage("Resume");
            Assert.That(panel.activeSelf, Is.False);
            Assert.That(turn.enabled, Is.EqualTo(turnEnabled));
            Assert.That(new[] { move, labels, motion }.All(c => c.enabled), Is.True);
            Assert.That(rotations.All(r => r.enabled), Is.True);
        }
    }

    [UnityTest]
    public IEnumerator OpeningFadeCanReverseAndFinishWithGameTimePaused()
    {
        yield return SceneManager.LoadSceneAsync(SolarSystem);
        var fade = SingleComponent("FadeCanvas");
        var group = fade.GetComponent<CanvasGroup>();
        Assert.That(group.alpha, Is.GreaterThan(0f), "The scene load event should start the opening fade.");
        Time.timeScale = 0f;
        fade.SendMessage("QuickFadeOut");
        yield return WaitForAlpha(group, 0f);
        fade.SendMessage("QuickFadeIn");
        yield return WaitForAlpha(group, 1f);
        fade.SendMessage("QuickFadeOut");
        yield return null;
        float current = group.alpha;
        fade.SendMessage("QuickFadeIn");
        Assert.That(group.alpha, Is.EqualTo(current));
        yield return WaitForAlpha(group, 1f);
    }

    [UnityTest]
    public IEnumerator PlanetSpinDoesNotRotateMoonOrbits()
    {
        yield return SceneManager.LoadSceneAsync(SolarSystem);
        CheckOrbits("Earth", "Moon");
        CheckOrbits("Mars", "Phobos", "Deimos");
        CheckOrbits("Jupiter", "Io", "Europa", "Ganymede", "Callisto");
        CheckOrbits("Saturn", "Titan");
    }

    [UnityTest]
    public IEnumerator RepeatedRequestsLoadEachDestinationOnce()
    {
        yield return SceneManager.LoadSceneAsync(MainMenu);
        var loaded = new List<string>();
        void RecordLoad(Scene scene, LoadSceneMode mode) => loaded.Add(scene.name);

        SceneManager.sceneLoaded += RecordLoad;
        try
        {
            yield return RequestTwice("MainMenuManager", "StartExploring", SolarSystem);
            SingleComponent("PauseMenuManager").SendMessage("Pause");
            yield return RequestTwice("PauseMenuManager", "BackToMainMenu", MainMenu);
            Assert.That(loaded, Is.EqualTo(new[] { SolarSystem, MainMenu }));
        }
        finally
        {
            SceneManager.sceneLoaded -= RecordLoad;
        }
    }

    [UnityTest]
    public IEnumerator SceneListenerIgnoresOtherScenesAfterReenable()
    {
        var host = new GameObject("Scene listener");
        Object.DontDestroyOnLoad(host);
        try
        {
            var listener = (Behaviour)host.AddComponent(System.Type.GetType("OnSceneLoad, Assembly-CSharp", true));
            int calls = 0;
            Field<UnityEvent>(listener, "OnLoad").AddListener(() => calls++);
            listener.enabled = false;
            yield return SceneManager.LoadSceneAsync(MainMenu);
            Assert.That(calls, Is.Zero);
            listener.enabled = true;
            yield return SceneManager.LoadSceneAsync(SolarSystem);
            Assert.That(calls, Is.Zero);
        }
        finally
        {
            Object.Destroy(host);
        }
    }

    private static IEnumerator RequestTwice(string managerName, string method, string destination)
    {
        var manager = SingleComponent(managerName);
        manager.SendMessage(method);
        manager.SendMessage(method);
        float deadline = Time.realtimeSinceStartup + 30f;
        while (SceneManager.GetActiveScene().name != destination)
        {
            Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), destination);
            yield return null;
        }
        yield return null;
    }

    private static IEnumerator WaitForAlpha(CanvasGroup group, float target)
    {
        float deadline = Time.realtimeSinceStartup + 3f;
        while (group.alpha != target)
        {
            Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), $"Fade did not reach {target}.");
            yield return null;
        }
    }

    private static void CheckOrbits(string planetName, params string[] moons)
    {
        var planet = GameObject.Find(planetName).transform;
        foreach (string moon in moons)
        {
            var orbit = GameObject.Find(moon + " Orbit").transform;
            Assert.That(orbit.parent, Is.EqualTo(planet.parent), moon);
            var rotation = orbit.rotation;
            planet.Rotate(Vector3.up, 90f);
            Assert.That(Quaternion.Angle(rotation, orbit.rotation), Is.LessThan(0.1f), moon);
        }
    }

    // Test assemblies cannot reference Unity's predefined Assembly-CSharp directly.
    private static MonoBehaviour[] Components(string className)
    {
        return Object.FindObjectsByType<MonoBehaviour>()
            .Where(component => component != null && component.GetType().FullName == className)
            .ToArray();
    }

    private static MonoBehaviour SingleComponent(string className)
    {
        var matches = Components(className);
        Assert.That(matches, Has.Length.EqualTo(1), className);
        return matches[0];
    }

    private static T Field<T>(Component component, string name) where T : class
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var field = component.GetType().GetField(name, flags);
        Assert.That(field, Is.Not.Null, name);
        var value = field.GetValue(component) as T;
        Assert.That(value, Is.Not.Null, name);
        return value;
    }
}
