using System;
using System.Threading.Tasks;
using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using Firebase.Extensions;
using Unity.VisualScripting;

[FirestoreData]
public struct PlayerData
{
    [FirestoreProperty("electronics")]
    public int Electronics { get; set; }

    [FirestoreProperty("metal")]
    public int Metal { get; set; }

    [FirestoreProperty("prestige")]
    public int Prestige { get; set; }

    [FirestoreProperty("rubber")]
    public int Rubber { get; set; }

    [FirestoreProperty("username")]
    public string Username { get; set; }
}

public class FirebaseManager : MonoBehaviour
{
    private FirebaseAuth auth;
    private FirebaseFirestore db;
    public FirebaseUser user;
    public static bool FirebaseInitialized = false;
    public static FirebaseManager instance;

    private void Awake()
    {
        instance = this;
    }

    // Método de ciclo de vida de Unity convertido a async
    public async Task<FirebaseAuth> InicializarFirebaseAsync()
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
        FirebaseInitialized = true;
        return auth;
    }

    public async void SetPlayerData(PlayerData playerData)
    {
        if (!GoogleAuthManager.SignedIn)
            return;

        string uid = auth.CurrentUser.UserId;
        DocumentReference docRef = db.Collection("players").Document(uid);
        DocumentSnapshot ds = await docRef.GetSnapshotAsync();
        await docRef.SetAsync(playerData);
    }

    public async void TryCreateUserTable(string uid)
    {
        DocumentReference docRef = db.Collection("players").Document(uid);
        DocumentSnapshot ds = await docRef.GetSnapshotAsync();


        if (ds.Exists)
            return;
        PlayerData newPlayer = new PlayerData
        {
            Electronics = 100,
            Metal = 100,
            Prestige = 0,
            Rubber = 100,
            Username = PlayerPrefs.GetString("Username")
        };
        await db.Collection("players").Document(uid).SetAsync(newPlayer);
    }

    public async Task<PlayerData> GetPlayerDataOnSever()
    {
        string uid = auth.CurrentUser.UserId;
        DocumentReference docRef = db.Collection("players").Document(uid);
        DocumentSnapshot ds = await docRef.GetSnapshotAsync();
        if (ds.Exists)
            return ds.ConvertTo<PlayerData>();
        return new PlayerData();
    }

    public async Task<PlayerData[]> GetTop10()
    {
        PlayerData[] playerData = new PlayerData[10];
        string uid = auth.CurrentUser.UserId;
        Query query = db.Collection("players").OrderByDescending("prestige").Limit(10);
        QuerySnapshot qa = await query.GetSnapshotAsync();
        int i = 0;
        foreach (var item in qa)
        {
            playerData[i] = item.ConvertTo<PlayerData>();
            i++;
        }
        return playerData;
    }
}