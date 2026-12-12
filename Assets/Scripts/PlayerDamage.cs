using StarterAssets;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class PlayerDamage : MonoBehaviour
{
    [HideInInspector]public static bool jugadorMuerto = false;
    [Header("Vida")]
    public int vida = 100;
    public Image BarraVida;
    public Image BarraVidaFondo;
    public float totalhealth = 100f;
    [Header("Inmunidad")]
    public float tiempoinmune = 2f;
    public bool esInmune = false;
    public float healingcd = 10f;
    public float tiempoSinRecibirDanio = 0f;  
    [HideInInspector] public PuntajeManager puntaje;
    private Coroutine curacion;
    public DanioEfectos efectosDanio;
    void Start()
    {
        puntaje = FindFirstObjectByType<PuntajeManager>();
        efectosDanio = FindFirstObjectByType<DanioEfectos>();
    }

    // Update is called once per frame
    void Update()
    {
        if (jugadorMuerto)
        {
            return;
        }
        if (vida < totalhealth)
        {
            tiempoSinRecibirDanio += Time.deltaTime;
            if (!esInmune && tiempoSinRecibirDanio >= healingcd && curacion == null)
            {
                curacion = StartCoroutine(CurarVida());
            }
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (jugadorMuerto || esInmune)
        {
            return;
        }     
        if (hit.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Received Damage");
            StartCoroutine(RecibirDanio(10));
        }
        else if (hit.gameObject.CompareTag("BigEnemy"))
        {
            Debug.Log("Received Damage");
            StartCoroutine(RecibirDanio(30));
        }
        else if (hit.gameObject.CompareTag("ToxicEnemy"))
        {
            Debug.Log("Received Damage");
            StartCoroutine(RecibirDanio(5));
            StartCoroutine(Poison());
        }
    }
    public IEnumerator RecibirDanio(float daño)
    {
        if (jugadorMuerto)
        {
            yield break;
        }
        efectosDanio.MostrarDanio();
        tiempoSinRecibirDanio = 0f;
        if (curacion != null)
        {
            StopCoroutine(curacion);
            curacion = null;
        }
        vida -= (int)daño;
        if (vida <= 0)
        {
            vida = 0;
            BarraVida.fillAmount = 0f;
            Die();
            yield break;
        }
        BarraVida.fillAmount = vida / totalhealth;
        esInmune = true;
        yield return new WaitForSeconds(tiempoinmune);
        yield return StartCoroutine(FondoVida());
        esInmune = false;
        yield return null;
    }
    public IEnumerator CurarVida()
    {
        while (vida < totalhealth)
        {
            BarraVida.fillAmount += Time.deltaTime;
            BarraVida.fillAmount = Mathf.Clamp01(BarraVida.fillAmount);
            vida = Mathf.RoundToInt(BarraVida.fillAmount * totalhealth);
            BarraVidaFondo.fillAmount = BarraVida.fillAmount;
            yield return null;
        }
        curacion = null;
    }
    public IEnumerator FondoVida()  
    {
        while (BarraVidaFondo.fillAmount > BarraVida.fillAmount)
        {
            BarraVidaFondo.fillAmount -= 0.01f;
            yield return new WaitForSeconds(0.05f);
        }
    }
    public IEnumerator Poison()
    {
        efectosDanio.ActivarVeneno();
        float poisonDuration = 5f;
        while (poisonDuration > 0)
        {
            if (jugadorMuerto)
            {
                yield break;
            }
            vida -= 8;
            BarraVida.fillAmount = vida / totalhealth;
            StartCoroutine(FondoVida());
            if (vida <= 0)
            {
                vida = 0;
                BarraVida.fillAmount = 0f;
                Die();
                yield break;
            }
            poisonDuration -= 1f;
            yield return new WaitForSeconds(1f);
        }
        efectosDanio.DesactivarVeneno();
    }
    public void Die()
    {
        if (jugadorMuerto)
        {
            return;
        }
        Debug.Log("Player has died");
        jugadorMuerto = true;
        StarterAssetsInputs.jugadorMuerto = true;
        Pistola.jugadorMuerto = true;
        StopAllCoroutines();
        curacion = null;
        puntaje.FinalizarPartida();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }
}
