using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorOrientacion : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += (escena, modo) =>
        {
            Screen.orientation = escena.name == "DebugRoom"
                ? ScreenOrientation.LandscapeLeft
                : ScreenOrientation.Portrait;
        };
    }
}