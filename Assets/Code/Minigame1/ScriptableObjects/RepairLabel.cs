using UnityEngine;
using UnityEngine.UI;
public struct LabelElements 
{
    public VehicleResourceType repairResourceType;
    public int repairCost;
    public float repairSuccesfullyBarPoints;
}
[CreateAssetMenu(fileName = "RepairLabel", menuName = "Scriptable Objects/RepairLabel")]
public class RepairLabel : ScriptableObject
{
    [SerializeField] private Button labelPrefab;
    LabelElements labelElements;
    public LabelElements GetLabelElements()
    {
        return labelElements;
    }
    public void SetLabelElements(VehicleResourceType _vehicleResourceType, int _repairCost)
    {
        labelElements.repairResourceType = _vehicleResourceType;
        labelElements.repairCost = _repairCost;
        labelElements.repairSuccesfullyBarPoints = 0;
    }
    public void SetRepairProgress(float progress)
    {
        labelElements.repairSuccesfullyBarPoints =
            Mathf.Clamp01(labelElements.repairSuccesfullyBarPoints + progress);
    }
}
