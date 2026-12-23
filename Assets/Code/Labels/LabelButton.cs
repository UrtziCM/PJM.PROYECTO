using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LabelButton : MonoBehaviour
{
    public delegate void ClickAction(LabelButton button);
    public event ClickAction OnClicked;
    [SerializeField] VehicleResourceType buttonResourceType;
    [SerializeField] Image repairBar;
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
    public Image GetRepairBar()
    {
        return repairBar;
    }
    public void SetRepairBarValue(float amountToRepair)
    {
        print("Amount: " + amountToRepair);
        repairBar.fillAmount += amountToRepair;
    }
    public bool isTheBarFull()
    {
        return repairBar.fillAmount >= 1;
    }
}