using UnityEngine;
using UnityEngine.SceneManagement;

public class ManejarEscena : MonoBehaviour
{
    private void Start()
    {
        Time.timeScale = 1.0f;
    }
    public void NivelNormal()
    {
        SceneManager.LoadScene("NivelNormal");
        Time.timeScale = 1.0f;
    }
    public void NivelInfinito()
    {
        SceneManager.LoadScene("NivelInfinito");
        Time.timeScale = 1.0f;
    }
    public void ReiniciarEscena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1.0f;
    }
}
