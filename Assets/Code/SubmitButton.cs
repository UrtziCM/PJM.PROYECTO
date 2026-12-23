using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SubmitButton : MonoBehaviour
{
    public Button button;

    public TMP_InputField inputField;
    public GameObject Loading;

    public void SubmitName()
    {
        button.interactable = false;
        PlayerPrefs.SetString("Username", inputField.text);
        Loading.SetActive(true);
    }
}
