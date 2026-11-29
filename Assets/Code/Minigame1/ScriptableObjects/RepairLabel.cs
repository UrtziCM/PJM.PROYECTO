using UnityEngine;
using UnityEngine.UI;
public struct LabelElements 
{
    public VehicleResourceType repairResourceType;
    public float repairCost;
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
    public void SetLabelElements(VehicleResourceType _vehicleResourceType, float _repairCost)
    {
        labelElements.repairResourceType = _vehicleResourceType;
        labelElements.repairCost = _repairCost;
    }
}
