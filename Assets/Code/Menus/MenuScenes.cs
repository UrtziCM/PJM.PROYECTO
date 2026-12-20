using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
public class MenuScenes : MonoBehaviour
{
    [SerializeField]List<MenuButton> buttons = new List<MenuButton>();
    [SerializeField] string button1Name;
    [SerializeField] string button2Name;
    [SerializeField] string button3Name;
    [SerializeField] string button4Name;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            buttons[i].OnClicked += ClickEvent;
        }
    }
    private void OnDisable()
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            buttons[i].OnClicked -= ClickEvent;
        }
    }
    void ClickEvent(string nameButton)
    {
        if (nameButton == "Minijuego1")
        {
            if (button1Name.Length == 0)
            {
                Debug.Log("Minijuego1Press");
                return;
            }
            SceneManager.LoadScene(button1Name);
        }
        else if (nameButton == "Minijuego2")
        {
            if (button2Name.Length == 0)
            {
                Debug.Log("Minijuego2Press");
                return;
            }
            SceneManager.LoadScene(button2Name);
        }
        else if (nameButton == "Minijuego3")
        {
            if (button3Name.Length == 0)
            {
                Debug.Log("Minijuego3Press");
                return;
            }
            SceneManager.LoadScene(button3Name);
        }
        else if (nameButton == "Minijuego4")
        {
            if (button4Name.Length == 0)
            {
                Debug.Log("Minijuego4Press");
                return;
            }
            SceneManager.LoadScene(button4Name);
        }
    }
}
