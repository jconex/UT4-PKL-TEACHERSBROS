using UnityEngine;
using UnityEngine.SceneManagement;

public class ManejadorDeEscenas : MonoBehaviour {
// Creamos una variable estática para almacenar la única instancia
    public static ManejadorDeEscenas Instance { get; private set; }
    public int nivelActual = 1;


    // Método Awake que se llama al inicio antes de que se active el objeto.
    private void Awake() {
    // Garantizamos que solo exista una instancia del ManejadorDeEscenas
        //Debug.Log("Nivel actual: Awake" + nivelActual);

        if (Instance == null) {
        //Debug.Log("Es nulo");
        Instance = this;
       // Destroy(gameObject);
        DontDestroyOnLoad(gameObject); // No destruimos el ManejadorDeEscenas
        } else { Destroy(gameObject);  // Si ya existe, destruimos el de nueva creación 
        //Debug.Log("NOOO Es nulo");
        }
    }
    // Método para cargar una nueva escena por nombre
    public void LoadScene(string sceneName) {
    /*if (ManejadorDeEscenas.Instance != null)
    {*/
    //Debug.Log("Intentando cargar escena");
    SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    //}
    }
    public void AvanzarNivel(bool avanzar)
    {
        if (nivelActual >= 4) //Final de niveles
        {
        //Debug.Log("No hay más niveles");
        AudioManager.instance.PlaySFX("wingame");
        ManejadorDeEscenas.Instance.LoadScene("EndGame");
        }
        else
        {
        //Debug.Log("Nivel actual: " + nivelActual);
        if (avanzar) this.nivelActual++;
        SceneManager.LoadScene("Level" + nivelActual, LoadSceneMode.Single);    
        }
        
    }
}