using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] bool win; //Variable para controlar si ha superado nivel para subrilo o no;
   // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            //SceneManager.LoadScene("Level1");
            if (win)
            {
            ManejadorDeEscenas.Instance.AvanzarNivel(true);
            }
            else
            ManejadorDeEscenas.Instance.AvanzarNivel(false);
    }
}
