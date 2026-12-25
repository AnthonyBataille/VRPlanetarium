using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private FadeCanvas menuFade;

    private readonly SceneTransition transition = new SceneTransition();

    public void StartExploring()
    {
        transition.Load(this, "SolarSystemScene", menuFade, fadeToBlack: false);
    }

    public void QuitApplication()
    {
        if (transition.IsLoading)
        {
            return;
        }

        Application.Quit();
    }
}
