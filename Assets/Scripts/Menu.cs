using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Menu : MonoBehaviour
{
    public GameObject Portada;
    public GameObject Seleccion;

    
    void Start()
    {
        Portada.SetActive(true);
        Seleccion.SetActive(false);
    }

    public void IniciarJuego()
    {
        Portada.SetActive(false);
        Seleccion.SetActive(true);
    }
    public void Volver()
    {
        Portada.SetActive(true);
        Seleccion.SetActive(false);
    }
}
