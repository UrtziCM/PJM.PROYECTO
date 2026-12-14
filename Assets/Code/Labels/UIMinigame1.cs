using UnityEngine;

public class UIMinigame1 : MonoBehaviour
{
    MenuButton[] labels;
    Inventory inventory;
    
    private void Awake()
    {
        labels = GetComponentsInChildren<MenuButton>();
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
    void Repair(MenuButton button)
    {
        RepairLabel[] repairLabels = inventory.GetCurrentCarTransform().gameObject.GetComponent<Car>().GetRepairLabels();
        
        for (int i = 0; i < labels.Length; i++)
        {
            if (button.GetButtonResourceType() == repairLabels[i].GetLabelElements().repairResourceType)
            {
                inventory.ChangeAmountOfResource(button.GetButtonResourceType(), -repairLabels[i].GetLabelElements().repairCost);
                print("Aumentamos repair" + repairLabels[i].GetLabelElements().repairResourceType.ToString());
            }
        }
    }
}
