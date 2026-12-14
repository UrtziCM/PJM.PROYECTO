using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MenuButton : MonoBehaviour
{
    public delegate void ClickAction(MenuButton button);
    public event ClickAction OnClicked;
    [SerializeField] VehicleResourceType buttonResourceType;
    public void OnClick()
    {
        if (OnClicked != null)
        {
            OnClicked(this);
        }
    }
    public VehicleResourceType GetButtonResourceType()
    {
        return buttonResourceType;
    }
}