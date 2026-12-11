using StarterAssets;
using TMPro;
using UnityEngine;

public class PuntajeManager : MonoBehaviour
{
    [Header("Puntaje")]
    public int puntajeActual = 0;
    private int recordPuntaje = 0;

    [Header("Interfaz")]
    public TMP_Text TextoPuntaje;
    public TMP_Text TextoPuntajeFinal;
    public TMP_Text TextoRecord;
    public GameObject PanelGameOver;
    public static bool gameOver = false;
    void Start()
    {
        puntajeActual = 0;
        recordPuntaje = PlayerPrefs.GetInt("RecordPuntaje", 0);
        PanelGameOver.SetActive(false);
        ActualizarTextoPuntaje();
        
    }
    public void SumarPuntos(int cantidad)
    {
        if (gameOver)
        {
            return;
        }

        puntajeActual += cantidad;
        ActualizarTextoPuntaje();
    }
    public void ActualizarTextoPuntaje()
    {
        TextoPuntaje.text = "Puntaje: " + puntajeActual.ToString();
    }
    public void FinalizarPartida()
    {
        gameOver = true;
        PanelGameOver.SetActive(true);
        TextoPuntajeFinal.text = "Puntaje Final: " + puntajeActual.ToString();
        if (puntajeActual > recordPuntaje)
        {
            recordPuntaje = puntajeActual;
            PlayerPrefs.SetInt("RecordPuntaje", recordPuntaje);
            PlayerPrefs.Save();
        }
        TextoRecord.text = "Record: " + recordPuntaje.ToString();
    }
}
