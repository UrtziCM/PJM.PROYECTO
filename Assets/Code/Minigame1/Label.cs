using UnityEngine;

public class Label : MonoBehaviour
{
    RepairLabel repairLabel;
    [SerializeField] VehicleResourceType vehicleResourceType;
    [SerializeField] float repairCost;

    private void Awake()
    {
        repairLabel = ScriptableObject.CreateInstance<RepairLabel>();
        repairLabel.name = this.name;
        repairLabel.SetLabelElements(vehicleResourceType, repairCost);
    }

    public RepairLabel GetRepairLabel()
    {
        return repairLabel;
    }
}
