using UnityEngine;

public class Car : MonoBehaviour
{
    [SerializeField] CarElements carElements;
    [SerializeField] RepairLabel[] labels;
    [SerializeField] float[] repairProgress;
    float carRadius = 9.1f;
    private void Awake()
    {
        RepairLabel[] repairLabels = carElements.GetRepairLabels();
        Label[] transformLabels = transform.GetComponentsInChildren<Label>();
        for (int i = 0; i < transformLabels.Length; i++)
        {
            labels[i] = transformLabels[i].GetRepairLabel();
        }
        repairProgress = new float[labels.Length];

        for (int i = 0; i < repairProgress.Length; i++)
        {
            repairProgress[i] = Random.Range(0,3)/ 4f;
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
    public float GetRepairProgress(int index)
    {
        return repairProgress[index];
    }
    public void SetRepairProgress(int index, float progress)
    {
        repairProgress[index] = Mathf.Clamp01(progress);
    }

    public void AddRepairProgress(int index, float amount)
    {
        repairProgress[index] = Mathf.Clamp01(
            repairProgress[index] + amount
        );
    }
}
