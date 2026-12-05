using System.Collections.Generic;
using UnityEngine;

public class Nodo
{
    public int gridX;
    public int gridY;
    public Vector3 posicionMundo;
    public List<Nodo> vecinos = new List<Nodo>();

    public GameObject monedaObj;
    public GameObject paredObj;
    public Renderer pisoRenderer;
    public Color colorPisoOriginal = Color.white;
    public bool esPuertaSalida = false;

    public bool visitado;
    public Nodo nodoPadre;
    public float costoAcumulado;
    public float peligroFantasma;

    public Nodo(int x, int y, Vector3 pos)
    {
        gridX = x;
        gridY = y;
        posicionMundo = pos;
    }
}