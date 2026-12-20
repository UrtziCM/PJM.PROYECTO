using UnityEngine;

public class MenuButton : MonoBehaviour
{
    public delegate void ClickAction(string buttonName);
    public event ClickAction OnClicked;
    public void OnClick()
    {
        if (OnClicked != null)
        {
            OnClicked(this.gameObject.name);
        }
    }
}
