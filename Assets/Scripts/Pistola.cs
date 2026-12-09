using UnityEngine;
using UnityEngine.InputSystem;

public class Pistola : MonoBehaviour
{
    public static bool jugadorMuerto = false;
    [Header("Shooting Settings")]
    public Camera camara;
    public GameObject proyectilPrefab;
    public Transform proyectilSpawnPoint;
    public float ShootForce = 20f;
    public ParticleSystem efectoDisparo;
    //public void OnShoot(InputValue value)
    //{
    //    if (jugadorMuerto)
    //    {
    //        return;
    //    }
    //    else if (!gameObject.activeInHierarchy)
    //    {
    //        return;
    //    }
    //    Debug.Log("Shoot");
    //    Shoot();
    //}
    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (jugadorMuerto)
            {
                return;
            }
            else if (!gameObject.activeInHierarchy)
            {
                return;
            }
            Debug.Log("Shoot");
            Shoot();
        }
    }
    public void Shoot()
    {
        if (jugadorMuerto)
        {
            return;
        }

        Ray rayo = camara.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        Vector3 puntoObjetivo = rayo.origin + rayo.direction * 100f;
        if (Physics.Raycast(rayo, out RaycastHit hit, 100f))
        {
            puntoObjetivo = hit.point;
            Debug.Log("Raycast detectó: " + hit.collider.name);
        }
        else
        {
            Debug.Log("Raycast no detectó ningún objeto");
        }
        Vector3 direccion = (puntoObjetivo - proyectilSpawnPoint.position).normalized;
        // Línea verde: dirección de la cámara
        Debug.DrawRay(rayo.origin, rayo.direction * 100f, Color.green, 3f);

        // Línea roja: dirección del proyectil
        Debug.DrawRay(proyectilSpawnPoint.position, direccion * 100f, Color.red, 3f);
        GameObject newProjectile = Instantiate(proyectilPrefab, proyectilSpawnPoint.position, Quaternion.LookRotation(direccion));
        Rigidbody rb = newProjectile.GetComponent<Rigidbody>();
        rb.linearVelocity = direccion * ShootForce;
        if (efectoDisparo != null)
        {
            efectoDisparo.Play();
        }
        Destroy(newProjectile, 3f);
    }
}
