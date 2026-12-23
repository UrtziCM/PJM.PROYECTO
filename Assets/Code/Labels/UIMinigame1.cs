using Unity.VisualScripting;
using UnityEngine;

public class UIMinigame1 : MonoBehaviour
{
    LabelButton[] labels;
    [SerializeField] int segments = 4;
    private void Awake()
    {
        labels = GetComponentsInChildren<LabelButton>();
        for (int i = 0; i < labels.Length; i++)
        {
            labels[i].OnClicked += Repair;
        }
    }
    private void OnDisable()
    {
        for (int i = 0; i < labels.Length; i++)
        {
            labels[i].OnClicked -= Repair;
        }
    }
    public void SetRepairSuccesfullyBarPoints()
    {
        Car currentCar = Inventory.inventory.GetCurrentCarTransform()
         .GetComponent<Car>();

        for (int i = 0; i < labels.Length; i++)
        {
            labels[i].GetRepairBar().fillAmount =
                currentCar.GetRepairProgress(i);
        }
    }
    void Repair(LabelButton button)
    {
        Car currentCar = Inventory.inventory.GetCurrentCarTransform()
         .GetComponent<Car>();

        RepairLabel[] repairLabels = currentCar.GetRepairLabels();

        for (int i = 0; i < repairLabels.Length; i++)
        {
            if (button.GetButtonResourceType() ==
                repairLabels[i].GetLabelElements().repairResourceType &&
                !button.isTheBarFull())
            {
                float progress = 1f / segments;

                bool hasResources = Inventory.inventory.ChangeAmountOfResource(button.GetButtonResourceType(), 
                    -repairLabels[i].GetLabelElements().repairCost );

                if (!hasResources)
                    return;

                currentCar.AddRepairProgress(i, progress);
                button.SetRepairBarValue(progress);

                print("Repair: " +
                    currentCar.GetRepairProgress(i));

                break;
            }
        }
    }
    bool AllLabelAreRepaired()
    {
        int totalLabels = labels.Length;
        int label = 0;
        for (int i = 0; i < labels.Length; i++)
        {
            if (labels[i].isTheBarFull())
            {
                label++;
            }
        }
        if (label == totalLabels)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
