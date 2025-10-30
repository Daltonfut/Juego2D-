using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    
    public void Jugar()
    {
        SceneManager.LoadScene("SampleScene"); 
    }

    
    public void Creditos()
    {
        Debug.Log("Mostrando créditos");
        
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego");
        Application.Quit();
    }

}
