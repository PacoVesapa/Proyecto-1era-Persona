using UnityEngine;

public class Lanzallamas : MonoBehaviour
{
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy") || other.gameObject.CompareTag("BigEnemy") || other.gameObject.CompareTag("ToxicEnemy"))
        {
            ReceiveDamage enemigo = other.gameObject.GetComponent<ReceiveDamage>();
            if (enemigo != null && enemigo.estadoActual == ReceiveDamage.EstadoEnemigo.Vivo)
            {
                enemigo.CambiarEstado(ReceiveDamage.EstadoEnemigo.Quemado);
            }
        }
    }
}
