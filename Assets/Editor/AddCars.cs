using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Car))]
public class AddCars : Editor
{
    Car car;
    Inventory inventory;
    private void Awake()
    {
        car = (Car)target;
        inventory = FindFirstObjectByType<Inventory>();
    }
    public override void OnInspectorGUI()
    {
        if (GUILayout.Button("AddCar") && Application.isPlaying)
        {
            inventory.AddCar(car);
        }
        if (GUILayout.Button("CheckCar") && Application.isPlaying)
        {
            inventory.CheckCars();
        }
    }
}
