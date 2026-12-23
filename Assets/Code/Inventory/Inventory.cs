using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
public enum VehicleResourceType
{
    Electric, Gum, Metal
}
[Serializable]
public class Resource
{
    [SerializeField] public VehicleResourceType vehicleResource;
    [SerializeField] public int amount;
}
public class Inventory : MonoBehaviour
{
    [SerializeField] List<Car> cars = new List<Car>();
    [SerializeField] Transform pivotCameraPrefab;
    [SerializeField] Transform pivotVehiclePrefab;
    [SerializeField] List<Transform> pivotsCamera = new List<Transform>();
    [SerializeField] List<Transform> pivotsVehicles = new List<Transform>();
    [SerializeField] List<Resource> resources = new List<Resource>();
    [SerializeField] TMP_Text[] labelsText = new TMP_Text[3];
    [SerializeField] TMP_Text[] resourcesText = new TMP_Text[3];
    int currentCarIndex;
    public static Inventory inventory;

    [SerializeField] UIMinigame1 minigame1;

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
    private IEnumerator Start()
    {
        currentCarIndex = 0;
        if (cars.Count > 0)
        {
            cars[currentCarIndex].gameObject.SetActive(true);
            cars[currentCarIndex].transform.position = pivotsVehicles[0].position;
            SetLabelsText();
            minigame1.SetRepairSuccesfullyBarPoints();
        }
        SetResourcesText();
        yield return new WaitUntil(() => { return FirebaseManager.instance.data != null; } );
        resources[0].amount = (int)FirebaseManager.instance.data.Electronics;
        resources[1].amount = (int)FirebaseManager.instance.data.Rubber;
        resources[2].amount = (int)FirebaseManager.instance.data.Metal;
    }
    void SetLabelsText()
    {
        for (int i = 0; i < labelsText.Length; i++)
        {
            labelsText[i].text = "Resource: " + cars[currentCarIndex].GetRepairLabels()[i].GetLabelElements().repairResourceType.ToString()
                + " RepairCost: " + cars[currentCarIndex].GetRepairLabels()[i].GetLabelElements().repairCost.ToString();
        }
    }
    void SetResourcesText()
    {
        for (int i = 0; i < resourcesText.Length; i++)
        {
            resourcesText[i].text = resources[i].vehicleResource.ToString() + " : " + resources[i].amount.ToString();
        }
    }
    public bool ChangeAmountOfResource(VehicleResourceType resourceType, int amountToChange)
    {
        for (int i = 0; i < resources.Count; i++)
        {
            if (resources[i].vehicleResource == resourceType &&
                resources[i].amount >= Mathf.Abs(amountToChange))
            {
                resources[i].amount += amountToChange;
                SetResourcesText();
                return true;
            }
        }

        return false;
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
        minigame1.SetRepairSuccesfullyBarPoints();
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
        minigame1.SetRepairSuccesfullyBarPoints();
    }
    public void CheckCars()
    {
        foreach (Car car in cars)
        {
            print(car);
        }
    }
}
