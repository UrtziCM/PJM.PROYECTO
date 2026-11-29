using UnityEngine;

[CreateAssetMenu(fileName = "CarElements", menuName = "Scriptable Objects/CarElements")]
public class CarElements : ScriptableObject
{
    [SerializeField] GameObject carModel;
    RepairLabel[] repairLabels = new RepairLabel[3];
    string carName;
    public RepairLabel[] GetRepairLabels()
    {
        return repairLabels;
    }
    public string GetCarName()
    {
        return carName;
    }
}
