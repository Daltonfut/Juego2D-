using TMPro;
using UnityEngine;

public class Puntos : MonoBehaviour
{
    public static Puntos instance;

    public TMP_Text textoNumeroPuntos;
    private int puntos;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        puntos = 0;
        textoNumeroPuntos.text = "0";
    }

    public void SumaPuntos()
    {
        puntos++;
        textoNumeroPuntos.text = puntos.ToString();
    }
}
