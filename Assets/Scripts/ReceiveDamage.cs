using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using static GeneradorDeOleadas;

public class ReceiveDamage : MonoBehaviour
{
    public int health = 100;
    [HideInInspector] public GeneradorDeOleadas waveManager;
    [HideInInspector] public TextMeshProUGUI HealthText;
    [HideInInspector] public Image healthbar;
    [HideInInspector] public Animator enemyAnimator;
    [HideInInspector] public NavMeshAgent agent;
    public float totalhealth = 100f;
    [HideInInspector]public CapsuleCollider hitbox;
    [HideInInspector] public PuntajeManager puntajemanager;
    [HideInInspector] public ControlarArmas controlador;
    [HideInInspector] public EnemyNavigation navegacion;
    float burnDuration = 5f;
    public GameObject Bateria;
    public enum EstadoEnemigo
    {
        Vivo,
        Quemado,
        Muerto
    }
    public EstadoEnemigo estadoActual = EstadoEnemigo.Vivo;
    void Start()
    {

        controlador = FindFirstObjectByType<ControlarArmas>();
        puntajemanager = FindFirstObjectByType<PuntajeManager>();
        enemyAnimator = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();
        hitbox = GetComponent<CapsuleCollider>();
        navegacion = GetComponent<EnemyNavigation>();
    }
    private void OnCollisionEnter(Collision other)
    {
        if (estadoActual == EstadoEnemigo.Muerto)
            return;
        if (other.gameObject.CompareTag("Projectile"))
        {
            Debug.Log("Received Damage");
            Destroy(other.gameObject);
            puntajemanager.SumarPuntos(10);
            controlador.AgregarEnergia(1.5f);
            health -= 10;
            healthbar.fillAmount = health / totalhealth;
            if (health >= 0)
            {
                HealthText.text = health.ToString();
            }
            if (health <= 0)
            {
                HealthText.text = "0";
                CambiarEstado(EstadoEnemigo.Muerto);
            }
        }
        else if (other.gameObject.CompareTag("Fire"))
        {
            Debug.Log("Received Burn Damage");
            CambiarEstado(EstadoEnemigo.Quemado);
        }
    }
    public void CambiarEstado(EstadoEnemigo nuevoEstado)
    {
        estadoActual = nuevoEstado;
        switch (estadoActual)
        {
            case EstadoEnemigo.Vivo:
                break;

            case EstadoEnemigo.Quemado:
                StartCoroutine(Burn());
                break;

            case EstadoEnemigo.Muerto:
                StartCoroutine(Death());
                break;
        }
    }
    public IEnumerator Burn()
    {
        if (estadoActual == EstadoEnemigo.Muerto)
            yield break;
        bool isBurning = true;
        burnDuration = 8f;
        while (isBurning && burnDuration > 0)
        {
            health -= 8;
            puntajemanager.SumarPuntos(5);
            healthbar.fillAmount = health / totalhealth;
            if (health >= 0)
            {
                HealthText.text = health.ToString();
            }
            if (health <= 0)
            {
                HealthText.text = "0";
                CambiarEstado(EstadoEnemigo.Muerto);
                isBurning = false;
                yield break;
            }
            yield return new WaitForSeconds(0.5f);
            burnDuration--;
        }
        if (estadoActual != EstadoEnemigo.Muerto)
        {
            CambiarEstado(EstadoEnemigo.Vivo);
        }
    }
    //Un sistema de que cuando muera, antes de destruirlo, suelte una bateria en su lugar
    public IEnumerator Death()
    {
        if (waveManager != null)
        {
            waveManager.EnemyDied();
        }
        puntajemanager.SumarPuntos(100);
        hitbox.enabled = false;
        agent.speed = 0;
        navegacion.isAlive = false;
        enemyAnimator.SetBool("IsDead", true);
        yield return new WaitForSecondsRealtime(3f);
        Vector3 spawnPosition = transform.position + new Vector3(0, -0.6f, 0); // Ajusta la altura según sea necesario
        int randomChance = Random.Range(0, 100);
        if (randomChance < 20) // 20% chance to drop a battery
        {
            Instantiate(Bateria, spawnPosition,Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
