using System.Collections;          // Importa librerías para colecciones básicas
using System.Collections.Generic;  // Importa colecciones genéricas (List, Dictionary, etc.)
using UnityEngine;                 // Importa las funciones principales de Unity

public class pausaEscena.cs : MonoBehaviour
{
    [SerializeField]                // Permite que la variable aparezca en el Inspector de Unity
    GameObject cartelPausa;         // Referencia al objeto que muestra el cartel de pausa (ej: un panel UI)

    // Update se ejecuta una vez por cada frame
    void Update()
    {
        // Detecta si el jugador presionó la tecla "P" en este frame
        if (Input.GetKeyDown(KeyCode.P))
        {
            // Si el tiempo está corriendo normalmente
            if (Time.timeScale == 1)
            {
                Time.timeScale = 0;             // Detiene el tiempo del juego (pausa)
                cartelPausa.SetActive(true);    // Activa el cartel de pausa en pantalla
            }

            // Si el tiempo estaba detenido
            else
            {
                Time.timeScale = 1;             // Reactiva el tiempo del juego
                cartelPausa.SetActive(false);   // Oculta el cartel de pausa
            }
        }
    }
}
