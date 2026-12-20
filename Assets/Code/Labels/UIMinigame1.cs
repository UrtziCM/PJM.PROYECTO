using Unity.VisualScripting;
using UnityEngine;

public class UIMinigame1 : MonoBehaviour
{
    LabelButton[] labels;
    Inventory inventory;
    [SerializeField] int segments = 4;
    private void Awake()
    {
        labels = GetComponentsInChildren<LabelButton>();
        for (int i = 0; i < labels.Length; i++)
        {
            labels[i].OnClicked += Repair;
        }
    }
    private void Start()
    {
        inventory = Inventory.inventory;
    }
    private void OnDisable()
    {
        for (int i = 0; i < labels.Length; i++)
        {
            labels[i].OnClicked -= Repair;
        }
    }
    void Repair(LabelButton button)
    {
        RepairLabel[] repairLabels = inventory.GetCurrentCarTransform().gameObject.GetComponent<Car>().GetRepairLabels();
        
        for (int i = 0; i < labels.Length; i++)
        {
            if (button.GetButtonResourceType() == repairLabels[i].GetLabelElements().repairResourceType && !button.isTheBarFull())
            {
                inventory.ChangeAmountOfResource(button.GetButtonResourceType(), -repairLabels[i].GetLabelElements().repairCost);
                float value = repairLabels[i].GetLabelElements().repairCost / (repairLabels[i].GetLabelElements().repairCost * (float)segments);
                button.SetRepairBarValue(value);
                print("Aumentamos repair" + repairLabels[i].GetLabelElements().repairResourceType.ToString());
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
