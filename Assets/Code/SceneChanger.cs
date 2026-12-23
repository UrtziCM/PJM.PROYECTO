using UnityEngine;

public class SceneChanger : MonoBehaviour
{
    public void MiniJuegoGARAJE()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MiniJuego1");
    }
    public void MiniJuegoGPS()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GeoposScene");
    }
    public void MiniJuegoAR() 
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("ARScene");
    }
    public void Rankings()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Socials");
    }
}
