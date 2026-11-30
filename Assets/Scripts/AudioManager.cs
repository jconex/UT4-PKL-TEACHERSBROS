using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour {
public static AudioManager instance; // Instancia única de la clase AudioManager
// Dos AudioSources para que se puedan reproducir efectos y música al mismo tiempo
public AudioSource sfxSource; // Componente AudioSource para efectos de sonido
public AudioSource musicSource; // Componente AudioSource para la música de fondo
// En vez de usar un vector de AudioClips vamos a utilizar un Diccionario
// en el que cargaremos directamente los recursos desde la jerarquía del proyecto
public Dictionary<string, AudioClip> sfxClips = new Dictionary<string, AudioClip>();
public Dictionary<string, AudioClip> musicClips = new Dictionary<string, AudioClip>();
// Método Awake que se llama al inicio antes de que se active el objeto. Útil para
// inicializarvariables u objetos que serán llamados por otros scripts
// (game managers, clases singleton, etc).
    private void Awake() {
    // Garantizamos que solo exista una instancia del AudioManager
        if (instance == null) instance = this;
        else { Destroy(gameObject); return; }
        DontDestroyOnLoad(gameObject); // No destruimos el AudioManager aunque cambie de escena
        LoadSFXClips(); // Cargamos los AudioClips (SFX) en los diccionarios
        LoadMusicClips(); // Cargamos los AudioClips (Music) en los diccionarios
        }
    // Método para cargar los efectos de sonido directamente desde las carpetas
    private void LoadSFXClips() {
    // Los recursos deben estar dentro de una carpeta denominada /Assets/Resources/SFX
    sfxClips["Jump"] = Resources.Load<AudioClip>("SFX/Jump");
    sfxClips["Shoot"] = Resources.Load<AudioClip>("SFX/Shoot");
    sfxClips["Hit"] = Resources.Load<AudioClip>("SFX/Hit");
    sfxClips["CollectCoin"] = Resources.Load<AudioClip>("SFX/Collect_Coin");
    sfxClips["Level_Complete"] = Resources.Load<AudioClip>("Music/Level_Complete");
    sfxClips["Alumno ayudado"] = Resources.Load<AudioClip>("Music/sonidoayudaalumno");
    sfxClips["Teletransporte"] = Resources.Load<AudioClip>("Music/Jingle_Achievement");
    sfxClips["winlevel"] = Resources.Load<AudioClip>("Music/WinGame enlevel");
    sfxClips["wingame"] = Resources.Load<AudioClip>("Music/WinGame engame");
    
    }
    // Método privado para cargar la música de fondo directamente desde las carpetas
    private void LoadMusicClips() {
    // Los recursos deben estar dentro de una carpeta denominada /Assets/Resources/Music
    musicClips["MainTheme"] = Resources.Load<AudioClip>("Music/Main_Theme");
    musicClips["InvincibilityTheme"] = Resources.Load<AudioClip>("Music/Invincibility_Theme");
    musicClips["musicafondo"] = Resources.Load<AudioClip>("Music/musicafondo");
    }
    // Método de la clase singleton para reproducir efectos de sonido
    public void PlaySFX(string clipName) {
        if (sfxClips.ContainsKey(clipName)) {
        sfxSource.clip = sfxClips[clipName];
        sfxSource.Play();
        } else {
        Debug.LogWarning("El AudioClip " + clipName + " no se encontró en el diccionario de sfxClips.");
        }
    }
    // Método de la clase singleton para reproducir música de fondo
    public void PlayMusic(string clipName) {
        if (musicClips.ContainsKey(clipName)) {
        musicSource.clip = musicClips[clipName];
        musicSource.Play();
        } else {
        Debug.LogWarning("El AudioClip " + clipName + " no se encontró en el diccionario de musicClips.");
        }
    }
    // Reproducimos la música de fondo (aunque lo normal es que vaya en el GameManager)
    private void Start() {
    AudioManager.instance.PlayMusic("musicafondo");
    }
}