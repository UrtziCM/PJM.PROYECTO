using UnityEngine;

public class Car : MonoBehaviour
{
    [SerializeField] CarElements carElements;
    [SerializeField] RepairLabel[] labels;
    float carRadius = 9.1f;
    private void Awake()
    {
        RepairLabel[] repairLabels = carElements.GetRepairLabels();
        Label[] transformLabels = transform.GetComponentsInChildren<Label>();
        for (int i = 0; i < transformLabels.Length; i++)
        {
            labels[i] = transformLabels[i].GetRepairLabel();
        }
        for (int i = 0; i < repairLabels.Length; i++)
        {
            repairLabels[i] = labels[i];
            print("Vehicle type: " + carElements.GetRepairLabels()[i].GetLabelElements().repairResourceType.ToString() 
                + " RepairCost: " + carElements.GetRepairLabels()[i].GetLabelElements().repairCost);
        }
        print(carElements.GetRepairLabels().Length);
    }
    public float GetCarRadius()
    {
        return carRadius;
    }
    public RepairLabel[] GetRepairLabels()
    {
        return labels;
    }
}
