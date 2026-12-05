using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Configuración de Simulación Pac-Man")]
    [Range(2, 6)]
    public int cantidadCompetidores = 6;

    [Header("Referencias del Laberinto y Podio")]
    public Camera camaraPrincipal;
    public GrafoLaberinto gestorLaberinto;
    public Transform vistaCamaraLaberinto;
    public Transform vistaCamaraPodio;

    [Header("UI Minimalista")]
    public TextMeshProUGUI textoCuentaRegresiva;

    private bool simulacionEnCurso = false;

    void Start()
    {
        if (textoCuentaRegresiva != null) textoCuentaRegresiva.gameObject.SetActive(false);
        StartCoroutine(EjecutarPartidaPacMan());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && !simulacionEnCurso)
        {
            StopAllCoroutines();
            StartCoroutine(EjecutarPartidaPacMan());
        }
    }

    IEnumerator EjecutarPartidaPacMan()
    {
        simulacionEnCurso = true;

        if (vistaCamaraLaberinto != null && camaraPrincipal != null)
        {
            camaraPrincipal.transform.position = vistaCamaraLaberinto.position;
            camaraPrincipal.transform.rotation = vistaCamaraLaberinto.rotation;
        }

        List<int> idsFiguras = new List<int>();
        List<bool> sonBotsBFS = new List<bool>();

        int total = Mathf.Clamp(cantidadCompetidores, 2, 6);
        for (int i = 0; i < total; i++)
        {
            idsFiguras.Add(i);
            sonBotsBFS.Add(i != 0);
        }

        gestorLaberinto.PrepararMinijuego(idsFiguras, sonBotsBFS);

        if (textoCuentaRegresiva != null)
        {
            textoCuentaRegresiva.gameObject.SetActive(true);
            string[] conteo = { "3", "2", "1", "¡VAMOS!" };
            foreach (string paso in conteo)
            {
                textoCuentaRegresiva.text = paso;
                yield return new WaitForSeconds(0.8f);
            }
            textoCuentaRegresiva.gameObject.SetActive(false);
        }

        gestorLaberinto.ArrancarAccionMinijuego();

        while (gestorLaberinto.minijuegoEnCurso)
        {
            yield return null;
        }
        yield return new WaitForSeconds(1f);

        if (vistaCamaraPodio != null && camaraPrincipal != null)
        {
            camaraPrincipal.transform.position = vistaCamaraPodio.position;
            camaraPrincipal.transform.rotation = vistaCamaraPodio.rotation;
        }

        yield return StartCoroutine(gestorLaberinto.MostrarPodioConRuleta(camaraPrincipal.transform));

        simulacionEnCurso = false;
        Debug.Log("[SISTEMA] Simulación completada. Presiona 'R' para volver a ejecutar.");
    }
}