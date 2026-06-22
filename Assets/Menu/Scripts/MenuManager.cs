using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // Esta función cargará la escena del juego/AR que hicieron 
    public void EntrarAlJuego()
    {
        // Cargamos la escena con el índice 1 (la escena de AR)
        SceneManager.LoadScene(1);
    }

    // Esta función cerrará la aplicación en el dispositivo móvil
    public void SalirDelJuego()
    {
        // Comando nativo para cerrar la app en celulares
        Application.Quit();
        
        // Mensaje de prueba para el editor de Unity (ya que en la PC no se cerrará la ventana de desarrollo)
        Debug.Log("La aplicación se ha cerrado con éxito.");
    }
}
