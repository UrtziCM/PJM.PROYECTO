using System;
using System.Threading.Tasks;
using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using Firebase.Extensions; 

public class FirebaseManager : MonoBehaviour
{
    private FirebaseAuth auth;
    private FirebaseFirestore db;

    // Método de ciclo de vida de Unity convertido a async
    private async void Start()
    {
        await InicializarFirebaseAsync();
    }

    public async Task InicializarFirebaseAsync()
    {
        try
        {
            var status = await FirebaseApp.CheckAndFixDependenciesAsync();

            if (status != DependencyStatus.Available)
            {
                throw new Exception($"No se pudieron resolver las dependencias de Firebase: {status}");
            }

            auth = FirebaseAuth.DefaultInstance;
            db = FirebaseFirestore.DefaultInstance;

            Debug.Log("Firebase Auth y Firestore inicializados correctamente.");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error crítico al inicializar Firebase: {ex.Message}");
        }
    }
}

