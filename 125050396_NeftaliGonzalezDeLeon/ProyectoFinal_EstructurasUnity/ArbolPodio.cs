using System.Collections.Generic;

public class ArbolPodio
{
    private class NodoArbol
    {
        public JugadorLaberinto dato;
        public NodoArbol izquierdo;
        public NodoArbol derecho;

        public NodoArbol(JugadorLaberinto j)
        {
            dato = j;
        }
    }

    private NodoArbol raiz;

    public void Insertar(JugadorLaberinto jugador)
    {
        raiz = InsertarRecursivo(raiz, jugador);
    }

    private NodoArbol InsertarRecursivo(NodoArbol actual, JugadorLaberinto nuevo)
    {
        if (actual == null) return new NodoArbol(nuevo);

        if (EsMejorQue(nuevo, actual.dato))
            actual.izquierdo = InsertarRecursivo(actual.izquierdo, nuevo);
        else
            actual.derecho = InsertarRecursivo(actual.derecho, nuevo);

        return actual;
    }

    private bool EsMejorQue(JugadorLaberinto a, JugadorLaberinto b)
    {
        if (a.yaEscapo != b.yaEscapo) return a.yaEscapo;
        if (a.yaEscapo && b.yaEscapo && a.ordenEscape != b.ordenEscape)
            return a.ordenEscape < b.ordenEscape;
        return a.monedasRecolectadas > b.monedasRecolectadas;
    }

    public List<JugadorLaberinto> ObtenerRankingOrdenado()
    {
        List<JugadorLaberinto> lista = new List<JugadorLaberinto>();
        RecorridoInOrder(raiz, lista);
        return lista;
    }

    private void RecorridoInOrder(NodoArbol nodo, List<JugadorLaberinto> lista)
    {
        if (nodo == null) return;
        RecorridoInOrder(nodo.izquierdo, lista);
        lista.Add(nodo.dato);
        RecorridoInOrder(nodo.derecho, lista);
    }
}