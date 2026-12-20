using System;
using UnityEngine;
using UnityEngine.UI;
using Firebase;
using Firebase.Auth;
using TMPro; 
using System.Threading.Tasks;

public class GoogleAuthManager : MonoBehaviour
{
    // Singleton básico
    public static GoogleAuthManager Instance { get; private set; }

    [Header("Configuración Google (OAuth 2.0)")]
    [Tooltip("ID de cliente Web (Web Client ID) de Google Cloud / Firebase Console")]
    [SerializeField] private string webClientId;

    [Header("Referencias de UI")]
    [SerializeField] private Button btnAccesoAnonimo;
    [SerializeField] private Button btnAccesoGoogle;
    [SerializeField] private Button btnCerrarSesion;
    [SerializeField] private TMP_Text txtEstado;
    [SerializeField] private TMP_Text txtDatosUsuario;

    private FirebaseAuth auth;
    private FirebaseUser currentUser;

    // Control de estado para bloquear solicitudes simultáneas y esperar limpieza de credenciales
    private bool isFirebaseReady = false;
    private bool isBusy = false;

    private void Awake()
    {
        //Singleton type shi
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        gameObject.name = "GoogleAuthManager";
        DontDestroyOnLoad(gameObject);

        // Vincular botones
        if (btnAccesoAnonimo != null)
            btnAccesoAnonimo.onClick.AddListener(OnClickAccesoAnonimo);

        if (btnAccesoGoogle != null)
            btnAccesoGoogle.onClick.AddListener(OnClickAccesoGoogle);

        if (btnCerrarSesion != null)
            btnCerrarSesion.onClick.AddListener(OnClickCerrarSesion);
    }

    private async void Start()
    {
        SetButtonsInteractable(false);
        ActualizarEstado("Inicializando Firebase...");
        LimpiarDatosUsuarioUI();

        try
        {
            Debug.Log("[Auth] Comprobando dependencias...");
            var tarea = FirebaseApp.CheckAndFixDependenciesAsync();
            var timeout = Task.Delay(15000);
            var completada = await Task.WhenAny(tarea, timeout);

            if (completada == timeout)
            {
                ActualizarEstado("Tiempo agotado al inicializar Firebase.");
                Debug.LogError("[Auth] CheckAndFixDependenciesAsync no respondió en 15 s.");
                return;
            }

            var dependencyStatus = await tarea;
            Debug.Log($"[Auth] Estado de dependencias: {dependencyStatus}");

            if (dependencyStatus == DependencyStatus.Available)
            {
                auth = FirebaseAuth.DefaultInstance;
                isFirebaseReady = true;

                if (auth.CurrentUser != null)
                {
                    currentUser = auth.CurrentUser;
                    ActualizarEstado("Sesión previa recuperada.");
                    ActualizarDatosUsuarioUI(currentUser);
                }
                else
                {
                    ActualizarEstado("Firebase listo. Elige un método de acceso.");
                }

                SetButtonsInteractable(true);
            }
            else
            {
                ActualizarEstado($"Error de dependencias Firebase: {dependencyStatus}");
                Debug.LogError($"[Auth] Error de dependencias: {dependencyStatus}");
            }
        }
        catch (Exception ex)
        {
            ActualizarEstado($"Error al inicializar Firebase: {ex.Message}");
            Debug.LogError($"[Auth] Excepción en Start: {ex}");
        }
    }


    // ACCESO ANÓNIMO
    public async void OnClickAccesoAnonimo()
    {
        if (!PuedeIniciarOperacion()) return;

        if (auth.CurrentUser != null)
        {
            ActualizarEstado("Ya hay una sesión activa. Cierra sesión primero.");
            return;
        }

        //TOCAS BOTON Y TE BLOQUEA EL RESTO DE BOTONES HASTA QUE ESTE LISTO 
        BloquearOperacion("Iniciando sesión anónima...");

        try
        {
            AuthResult result = await auth.SignInAnonymouslyAsync();
            currentUser = auth.CurrentUser ?? result.User;  // SI AUTH.CURRENTUSER ES NULL, CUREENTEUSER = RESULT.USER

            ActualizarEstado("Acceso anónimo completado.");
            ActualizarDatosUsuarioUI(currentUser);
            Debug.Log($"[Auth] Sesión anónima iniciada. UID: {currentUser.UserId}");
        }
        catch (Exception ex)
        {
            ActualizarEstado($"Error en acceso anónimo: {ex.Message}");
            Debug.LogError($"[Auth] Error anónimo: {ex}");
        }
        finally
        {
            DesbloquearOperacion();
        }
    }


    // ACCESO CON GOOGLE (PUENTE NATIVO ANDROID)
    public void OnClickAccesoGoogle()
    {
        if (!PuedeIniciarOperacion()) return;

        if (auth.CurrentUser != null)
        {
            ActualizarEstado("Ya hay una sesión activa. Cierra sesión primero.");
            return;
        }

        if (string.IsNullOrWhiteSpace(webClientId))
        {
            ActualizarEstado("Error: Configura el Web Client ID en el Inspector.");
            Debug.LogError("[GoogleAuth] webClientId está vacío.");
            return;
        }

        BloquearOperacion("Abriendo selector de cuentas de Google...");

#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var bridge = new AndroidJavaClass("com.euneiz.googlesignin.GoogleSignInBridge"))
            {
                bridge.CallStatic("startSignIn", activity, webClientId);
            }
        }
        catch (Exception ex)
        {
            ActualizarEstado($"Error al invocar el puente Android: {ex.Message}");
            Debug.LogError($"[GoogleAuth] Excepción JNI startSignIn: {ex}");
            DesbloquearOperacion();
        }
#else
        ActualizarEstado("El inicio de sesión con Google solo funciona compilado en Android.");
        Debug.LogWarning("[GoogleAuth] Intento de inicio con Google fuera de dispositivo Android.");
        DesbloquearOperacion();
#endif
    }


    // CIERRE DE SESIÓN Y LIMPIEZA DE CREDENCIALES
    public void OnClickCerrarSesion()
    {
        if (!PuedeIniciarOperacion()) return;

        BloquearOperacion("Cerrando sesión...");

        try
        {
            if (auth != null && auth.CurrentUser != null)
                auth.SignOut();
        }
        catch (Exception ex)
        {
            Debug.LogError($"[Auth] Error en SignOut: {ex}");
        }

        currentUser = null;
        LimpiarDatosUsuarioUI();

        // En Android, limpiar el estado de Credential Manager antes de permitir otro login
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            ActualizarEstado("Limpiando credenciales en Android...");
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var bridge = new AndroidJavaClass("com.euneiz.googlesignin.GoogleSignInBridge"))
            {
                bridge.CallStatic("clearCredentialState", activity);
            }
            // Nota: NO desbloqueamos aquí; esperamos a OnGoogleCredentialStateCleared o OnGoogleCredentialStateClearError
        }
        catch (Exception ex)
        {
            ActualizarEstado($"Error al limpiar estado de credenciales: {ex.Message}");
            Debug.LogError($"[GoogleAuth] Excepción JNI clearCredentialState: {ex}");
            DesbloquearOperacion();
        }
#else
        ActualizarEstado("Sesión cerrada correctamente.");
        Debug.Log("[Auth] Sesión cerrada (Editor/No-Android).");
        DesbloquearOperacion();
#endif
    }

    // CALLBACKS NATIVOS (UnitySendMessage -> GoogleAuthManager)

    /// Recibe el ID Token desde Kotlin y lo intercambia por una credencial de Firebase.
    /// No guarda ni imprime el token por seguridad.

    public async void OnGoogleSignInSuccess(string idToken)
    {
        if (string.IsNullOrEmpty(idToken))
        {
            ActualizarEstado("Error: El token recibido está vacío.");
            DesbloquearOperacion();
            return;
        }

        ActualizarEstado("Autenticando con Firebase...");

        try
        {
            Credential credential = GoogleAuthProvider.GetCredential(idToken, null);
            FirebaseUser user = await auth.SignInWithCredentialAsync(credential);

            // Confirmar sesión consultando auth.CurrentUser
            currentUser = auth.CurrentUser ?? user;

            if (currentUser != null)
            {
                ActualizarEstado("Sesión iniciada con Google.");
                ActualizarDatosUsuarioUI(currentUser);
                Debug.Log($"[GoogleAuth] Login correcto en Firebase. UID: {currentUser.UserId}");
            }
            else
            {
                ActualizarEstado("Error: Firebase no devolvió un usuario activo.");
            }
        }
        catch (Exception ex)
        {
            ActualizarEstado($"Error al autenticar en Firebase: {ex.Message}");
            Debug.LogError($"[GoogleAuth] Error SignInWithCredentialAsync: {ex.Message}");
        }
        finally
        {
            DesbloquearOperacion();
        }
    }

    public void OnGoogleSignInError(string message)
    {
        ActualizarEstado($"Error en Google Sign-In: {message}");
        Debug.LogError($"[GoogleAuth] OnGoogleSignInError: {message}");
        DesbloquearOperacion();
    }

    public void OnGoogleSignInCancelled(string message)
    {
        ActualizarEstado($"Inicio de sesión cancelado: {message}");
        Debug.LogWarning($"[GoogleAuth] OnGoogleSignInCancelled: {message}");
        DesbloquearOperacion();
    }

    public void OnGoogleCredentialStateCleared(string message)
    {
        ActualizarEstado("Sesión cerrada y credenciales limpiadas. Listo para otro acceso.");
        Debug.Log($"[GoogleAuth] OnGoogleCredentialStateCleared: {message}");
        DesbloquearOperacion();
    }
    public void OnGoogleCredentialStateClearError(string message)
    {
        ActualizarEstado($"Sesión local cerrada, pero falló la limpieza de credenciales: {message}");
        Debug.LogError($"[GoogleAuth] OnGoogleCredentialStateClearError: {message}");
        // Desbloqueamos para que el usuario no quede atrapado, mostrando el error en pantalla
        DesbloquearOperacion();
    }


    // UTILIDADES Y GESTIÓN DE UI
    private bool PuedeIniciarOperacion()
    {
        if (!isFirebaseReady || auth == null)
        {
            ActualizarEstado("Firebase aún no está listo.");
            return false;
        }
        if (isBusy)
        {
            Debug.LogWarning("[Auth] Operación en curso. Solicitud ignorada.");
            return false;
        }
        return true;
    }
    private void BloquearOperacion(string mensajeEstado)
    {
        isBusy = true;
        SetButtonsInteractable(false);
        ActualizarEstado(mensajeEstado);
    }
    private void DesbloquearOperacion()
    {
        isBusy = false;
        SetButtonsInteractable(true);
    }
    private void ActualizarEstado(string mensaje)
    {
        if (txtEstado != null)
            txtEstado.text = mensaje;
    }
    private void ActualizarDatosUsuarioUI(FirebaseUser user)
    {
        if (txtDatosUsuario == null) return;
        if (user == null)
        {
            LimpiarDatosUsuarioUI();
            return;
        }
        string tipo = user.IsAnonymous ? "Anónimo" : "Google";
        string nombre = string.IsNullOrEmpty(user.DisplayName) ? "Sin nombre" : user.DisplayName;
        string email = string.IsNullOrEmpty(user.Email) ? "Sin correo" : user.Email;
        txtDatosUsuario.text = $"Proveedor: {tipo}\n" +
        $"UID: {user.UserId}\n" +
        $"Nombre: {nombre}\n" +
        $"Email: {email}";
    }
    private void LimpiarDatosUsuarioUI()
    {
        if (txtDatosUsuario != null)
            txtDatosUsuario.text = "Sin usuario autenticado.";
    }
    private void SetButtonsInteractable(bool interactable)
    {
        if (btnAccesoAnonimo != null)
            btnAccesoAnonimo.interactable = interactable;
        if (btnAccesoGoogle != null)
            btnAccesoGoogle.interactable = interactable;
        if (btnCerrarSesion != null)
            btnCerrarSesion.interactable = interactable;
    }
    private void OnDestroy()
    {
        if (btnAccesoAnonimo != null)
            btnAccesoAnonimo.onClick.RemoveListener(OnClickAccesoAnonimo);
        if (btnAccesoGoogle != null)
            btnAccesoGoogle.onClick.RemoveListener(OnClickAccesoGoogle);
        if (btnCerrarSesion != null)
            btnCerrarSesion.onClick.RemoveListener(OnClickCerrarSesion);
    }
}
