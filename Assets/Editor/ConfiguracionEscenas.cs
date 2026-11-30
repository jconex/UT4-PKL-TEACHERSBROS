using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class ConfiguradorEscenasProyecto
{
    private const string rutaSampleScene = "Assets/Scenes/SampleScene.unity";
    
    // Lista ordenada de las escenas que se añadirán al Build Profile
    private static readonly string[] rutasEscenas = new string[]
    {
        "Assets/Scenes/Menu.unity",
        "Assets/Scenes/Level1.unity",
        "Assets/Scenes/LostGame.unity",
        "Assets/Scenes/WinGame.unity",
        "Assets/Scenes/WorldMap.unity"
    };

    [MenuItem("ToolsJCAG/Configurar Proyecto y Escenas")]
    public static void ConfigurarProyecto()
    {
        // 1. Mostrar cuadro de diálogo con la advertencia
        string mensaje = "Antes de ejecutar asegúrate:\n\n" +
                         "1.- Haber cambiado el Input System a Both\n" +
                         "2.- Poner el Display Aspect Ratio en 16:9";

        bool confirmar = EditorUtility.DisplayDialog(
            "Confirmación de configuración",
            mensaje,
            "Continuar y configurar",
            "Cancelar"
        );

        // Si el usuario pulsa Cancelar, se detiene la ejecución
        if (!confirmar) return;

        // 2. Verificar que todas las escenas existen en el proyecto
        foreach (string ruta in rutasEscenas)
        {
            if (!File.Exists(ruta))
            {
                Debug.LogError($"Falta la escena en: {ruta}. Asegúrate de importar el paquete y revisar las rutas.");
                return;
            }
        }

        // 3. Abrir la escena Menu (índice 0) para liberar SampleScene si estaba abierta
        EditorSceneManager.OpenScene(rutasEscenas[0]);

        // 4. Eliminar SampleScene si todavía existe
        if (File.Exists(rutaSampleScene))
        {
            AssetDatabase.DeleteAsset(rutaSampleScene);
            Debug.Log("SampleScene eliminada correctamente.");
        }

        // 5. Añadir todas las escenas al Build Profile en el orden especificado
        List<EditorBuildSettingsScene> escenasBuild = new List<EditorBuildSettingsScene>();
        
        foreach (string ruta in rutasEscenas)
        {
            escenasBuild.Add(new EditorBuildSettingsScene(ruta, true));
        }

        EditorBuildSettings.scenes = escenasBuild.ToArray();
        AssetDatabase.Refresh();

        Debug.Log("¡Proyecto configurado! Todas las escenas han sido añadidas al Build Profile.");
    }
}
