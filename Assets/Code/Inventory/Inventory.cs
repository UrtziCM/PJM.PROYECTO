using System.Collections.Generic;
using UnityEngine;
public enum VehicleResourceType
{
    Electric, Gum, Metal
}
public class Inventory : MonoBehaviour
{
    [SerializeField] List<Car> cars = new List<Car>();
    [SerializeField] List<Transform> pivotsCamera = new List<Transform>();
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
        currentCarIndex = 0;
        if (cars.Count > 0)
        {
            cars[currentCarIndex].gameObject.SetActive(true);
            cars[currentCarIndex].transform.position = pivotsCamera[0].position;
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
    public void AddCar(Car car)
    {
        cars.Add(car);
    }
    public void CheckCars()
    {
        foreach (Car car in cars)
        {
            print(car);
        }
    }
}
