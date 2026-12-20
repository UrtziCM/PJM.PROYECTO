using System;
using System.Threading.Tasks;
using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using Firebase.Extensions;

[FirestoreData]
public class PlayerData
{
    [FirestoreProperty("username")]
    public string Username { get; set; }

    [FirestoreProperty("prestige")]
    public long Prestige { get; set; }

    [FirestoreProperty("metal")]
    public long Metal { get; set; }

    [FirestoreProperty("rubber")]
    public long Rubber { get; set; }

    [FirestoreProperty("electronics")]
    public long Electronics { get; set; }
}

public class FirebaseManager : MonoBehaviour
{
    private FirebaseAuth auth;
    public FirebaseFirestore db;
    public PlayerData data;
    public Task<PlayerData[]> top10 => GetPlayerTopTen();
    private const string PLAYER_COLLECTION = "players";
    public static FirebaseManager instance { get; private set; }

    // Método de ciclo de vida de Unity convertido a async
    private async void Start()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
        instance = this;

        await InicializarFirebaseAsync();
        data = await LoadPlayerDataAsync();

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

    public async Task<PlayerData> LoadPlayerDataAsync()
    {
        if (auth.CurrentUser == null)
        {
            return null;
        }

        string uid = auth.CurrentUser.UserId;
        DocumentReference docRef = db.Collection(PLAYER_COLLECTION).Document(uid);
        DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();

        if (snapshot.Exists)
        {
            PlayerData data = snapshot.ConvertTo<PlayerData>();
            return data;
        }
        else
        {
            PlayerData newPlayer = new PlayerData
            {
                Username = string.IsNullOrWhiteSpace(auth.CurrentUser.DisplayName)
                ? "INVALID_USERNAME" // si el username es "" o null
                : auth.CurrentUser.DisplayName,
                Prestige = 0L, // L porque long
                Metal = 100L,
                Rubber = 100L,
                Electronics = 100L
            };
            await docRef.SetAsync(newPlayer);
            return newPlayer;
        }
    }

    public async Task<PlayerData[]> GetPlayerTopTen()
    {

        CollectionReference playersRef = db.Collection(PLAYER_COLLECTION);
        Query query = playersRef.OrderByDescending("prestige").Limit(10); // el top-10
        QuerySnapshot querySnapshot = await query.GetSnapshotAsync();
        PlayerData[] pda = new PlayerData[10];
        if (querySnapshot.Count > 0)
        {
            int i = 0;
            foreach (DocumentSnapshot playerData in querySnapshot.Documents)
            {
                pda[i++] = playerData.ConvertTo<PlayerData>();
            }
        }
        return pda;
    }

    public async void UpdateDataInDB()
    {
        string uid = auth.CurrentUser.UserId;
        DocumentReference docRef = db.Collection(PLAYER_COLLECTION).Document(uid);
        await docRef.SetAsync(data);
    }
}

