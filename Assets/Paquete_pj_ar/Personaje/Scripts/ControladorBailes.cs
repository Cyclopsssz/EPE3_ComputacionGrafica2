using UnityEngine;

public class ControladorBailes : MonoBehaviour
{
    public void ActivarBaile1()
    {
        // Busca al personaje en la escena usando el Tag
        GameObject personajeAR = GameObject.FindWithTag("Player");
        
        if (personajeAR != null)
        {
            // Si lo encuentra, saca su Animator y activa el trigger
            Animator anim = personajeAR.GetComponent<Animator>();
            anim.SetTrigger("Baile1");
        }
        else
        {
            Debug.LogWarning("No se encontró al personaje para el Baile 1.");
        }
    }

    public void ActivarBaile2()
    {
        GameObject personajeAR = GameObject.FindWithTag("Player");
        
        if (personajeAR != null)
        {
            Animator anim = personajeAR.GetComponent<Animator>();
            anim.SetTrigger("Baile2");
        }
        else
        {
            Debug.LogWarning("No se encontró al personaje para el Baile 2.");
        }
    }

    // NUEVA FUNCIÓN PARA DETENER EL BAILE
    public void DetenerBailes()
    {
        GameObject personajeAR = GameObject.FindWithTag("Player");
        
        if (personajeAR != null)
        {
            Animator anim = personajeAR.GetComponent<Animator>();
            anim.SetTrigger("VolverIdle");
        }
        else
        {
            Debug.LogWarning("No se encontró al personaje para detenerlo.");
        }
    }
}