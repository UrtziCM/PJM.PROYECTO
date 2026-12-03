using System.Collections.Generic;
using TMPro;
using UnityEngine;
public enum VehicleResourceType
{
    Electric, Gum, Metal
}
public class Inventory : MonoBehaviour
{
    [SerializeField] List<Car> cars = new List<Car>();
    [SerializeField] Transform pivotCameraPrefab;
    [SerializeField] Transform pivotVehiclePrefab;
    [SerializeField] List<Transform> pivotsCamera = new List<Transform>();
    [SerializeField] List<Transform> pivotsVehicles = new List<Transform>();
    [SerializeField] TMP_Text[] labelsText = new TMP_Text[3];
    int currentCarIndex;
    public static Inventory inventory;

    private void Awake()
    {
        if (inventory == null)
        {
            inventory = this;
        }
        else 
        {
            Destroy(this.gameObject);
        }
       
    }
    private void Start()
    {
        currentCarIndex = 0;
        if (cars.Count > 0)
        {
            cars[currentCarIndex].gameObject.SetActive(true);
            cars[currentCarIndex].transform.position = pivotsVehicles[0].position;
            SetLabelsText();
        }
    }
    void SetLabelsText()
    {
        for(int i = 0; i < labelsText.Length; i++)
        {
            labelsText[i].text = "Resource: " + cars[currentCarIndex].GetRepairLabels()[i].GetLabelElements().repairResourceType.ToString()
                + " RepairCost: " + cars[currentCarIndex].GetRepairLabels()[i].GetLabelElements().repairCost.ToString();
        }
    }
    public List<Transform> GetPivots()
    {
        return pivotsCamera;
    }
    public Transform GetCurrentCarTransform()
    {
        return cars[currentCarIndex].transform;
    }
    public void ChangeCurrentCar(int index)
    {
        if (index < 0 || index >= cars.Count)
        {
            return;
        }
        currentCarIndex = index;
        cars[currentCarIndex].gameObject.SetActive(true);
        SetLabelsText();
    }   
    public void AddCar(Car car)
    {
        cars.Add(car);
        Debug.Log(cars.Count.ToString());
        Transform newPivotCamera = Instantiate(pivotCameraPrefab, pivotsCamera[cars.Count - 2].position + new Vector3(18, 0, 0), Quaternion.identity);
        Transform newPivotVehicle = Instantiate(pivotVehiclePrefab, pivotsVehicles[cars.Count - 2].position + new Vector3(18, 0, 0), Quaternion.identity);
        car.transform.position = newPivotVehicle.position;
        pivotsCamera.Add(newPivotCamera);
        pivotsVehicles.Add(newPivotVehicle);
    }
    public void CheckCars()
    {
        foreach (Car car in cars)
        {
            print(car);
        }
    }
}
