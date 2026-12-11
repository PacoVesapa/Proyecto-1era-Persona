using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ControlarArmas : MonoBehaviour
{
    [Header("Armas")]
    public GameObject pistola;
    public GameObject lanzallamas;
    [Header("Energia")]
    private bool usandoLanzallamas = false;
    public static float energiaActual = 0;
    public Image energiaBarra;

    public void AgregarEnergia(float cantidad)
    {
        energiaActual += cantidad;
        if (energiaActual > 100)
        {
            energiaActual = 100;
        }
        energiaBarra.fillAmount = energiaActual / 100f;
    }
    void Start()
    {
        pistola.SetActive(true);
        lanzallamas.SetActive(false);
    }
    public void OnGunSwap()
    {
        if (energiaActual == 100)
        {
            usandoLanzallamas = true;
            pistola.SetActive(false);
            lanzallamas.SetActive(true);
            StartCoroutine(Desgaste());
        }
    }
    public IEnumerator Desgaste()
    {
        while (usandoLanzallamas)
        {
            energiaActual -= 5 * Time.deltaTime;
            energiaBarra.fillAmount = energiaActual / 100f;
            if (energiaActual <= 0)
            {
                energiaActual = 0;
                usandoLanzallamas = false;
                pistola.SetActive(true);
                lanzallamas.SetActive(false);
                yield break;
            }
            yield return null;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Battery"))
        {
            AgregarEnergia(20);
            Destroy(other.gameObject);
        }
    }
}
