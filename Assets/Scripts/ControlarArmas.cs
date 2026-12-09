using UnityEngine;

public class ControlarArmas : MonoBehaviour
{
    [Header("Armas")]
    public GameObject pistola;
    public GameObject lanzallamas;

    private bool usandoLanzallamas = false;
    void Start()
    {
        pistola.SetActive(true);
        lanzallamas.SetActive(false);
    }
    public void OnGunSwap()
    {
        usandoLanzallamas = !usandoLanzallamas;
        pistola.SetActive(!usandoLanzallamas);
        lanzallamas.SetActive(usandoLanzallamas);
    }
}
