using UnityEngine;
using TMPro;

public class TutorialInicial : MonoBehaviour
{
    public GameObject panelTutorial;
    public TextMeshProUGUI titulo;
    public TextMeshProUGUI descripcion;

    private int pasoActual = 0;

    private string[] titulos =
    {
        "Tutorial",
        "Movimiento",
        "Interacción",
        "Inventario",
        "Buena Suerte"
    };

    private string[] instrucciones =
    {
        "Bienvenido al juego. Aprende los controles antes de comenzar.",
        "Utiliza A y D para desplazarte por el escenario.",
        "Presiona E para interactuar con objetos y personajes.",
        "Presiona I para abrir el inventario y revisar tus objetos.",
        "Puedes comenzar tu aventura.",
       
    };

    void Start()
    {
        panelTutorial.SetActive(true);
        MostrarPaso();
    }

    public void SiguientePaso()
    {
        pasoActual++;

        if (pasoActual >= titulos.Length)
        {
            panelTutorial.SetActive(false);
            return;
        }

        MostrarPaso();
    }

    void MostrarPaso()
    {
        titulo.text = titulos[pasoActual];
        descripcion.text = instrucciones[pasoActual];
    }
}
