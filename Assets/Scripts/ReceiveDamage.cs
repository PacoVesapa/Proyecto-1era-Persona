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
    public TextMeshProUGUI HealthText;
    public Image healthbar;
    public Animator enemyAnimator;
    public NavMeshAgent agent;
    public float totalhealth = 100f;
    public CapsuleCollider hitbox;
    float burnDuration = 5f;
    public enum EstadoEnemigo
    {
        Vivo,
        Quemado,
        Muerto
    }
    public EstadoEnemigo estadoActual = EstadoEnemigo.Vivo;
    void Start()
    {
        enemyAnimator = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();
        hitbox = GetComponent<CapsuleCollider>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (estadoActual != EstadoEnemigo.Vivo)
            return;
        if (other.gameObject.CompareTag("Projectile"))
        {
            Debug.Log("Received Damage");
            Destroy(other.gameObject);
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
        burnDuration = 5f;
        while (isBurning && burnDuration > 0)
        {
            health -= 5;
            healthbar.fillAmount = health / totalhealth;
            if (health >= 0)
            {
                HealthText.text = health.ToString();
            }
            if (health <= 0)
            {
                CambiarEstado(EstadoEnemigo.Muerto);
                isBurning = false;
                break;
            }
            yield return new WaitForSeconds(0.5f);
            burnDuration--;
        }
        estadoActual = EstadoEnemigo.Vivo;
    }
    public IEnumerator Death()
    {
        if (waveManager != null)
        {
            waveManager.EnemyDied();
        }
        hitbox.enabled = false;
        agent.speed = 0;
        enemyAnimator.SetBool("IsDead", true);
        yield return new WaitForSecondsRealtime(3f);
        Destroy(gameObject);
    }
}
