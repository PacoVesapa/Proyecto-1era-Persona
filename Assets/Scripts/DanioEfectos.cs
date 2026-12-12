using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DanioEfectos : MonoBehaviour
{
    [Header("Efectos de Daño")]
    public Image Sangre;
    public Image Veneno;

    private Coroutine efectoDanio;

    void Start()
    {
        Sangre.canvasRenderer.SetAlpha(0f);
        Veneno.enabled = false;
    }

    // VIÑETA ROJA
    public void MostrarDanio()
    {
        if (efectoDanio != null)
        {
            StopCoroutine(efectoDanio);
        }

        efectoDanio = StartCoroutine(EfectoDanio());
    }

    IEnumerator EfectoDanio()
    {
        Sangre.CrossFadeAlpha(0.8f, 0.1f, false);

        yield return new WaitForSeconds(1.5f);

        Sangre.CrossFadeAlpha(0f, 0.7f, false);

        yield return new WaitForSeconds(0.7f);

        efectoDanio = null;
    }

    // VIÑETA VERDE
    public void ActivarVeneno()
    {
        Veneno.enabled = true;
    }

    public void DesactivarVeneno()
    {
        Veneno.enabled = false;
    }
}
