using System.Collections.Generic;

public class ColaPrioridad
{
    private List<Nodo> monticulo = new List<Nodo>();

    public int Cantidad => monticulo.Count;

    public void Encolar(Nodo nodo)
    {
        monticulo.Add(nodo);
        int i = monticulo.Count - 1;

        while (i > 0)
        {
            int padre = (i - 1) / 2;
            if (monticulo[i].costoAcumulado >= monticulo[padre].costoAcumulado)
                break;

            Nodo temp = monticulo[i];
            monticulo[i] = monticulo[padre];
            monticulo[padre] = temp;
            i = padre;
        }
    }

    public Nodo Desencolar()
    {
        if (monticulo.Count == 0) return null;

        Nodo raiz = monticulo[0];
        int ultimo = monticulo.Count - 1;
        monticulo[0] = monticulo[ultimo];
        monticulo.RemoveAt(ultimo);

        int i = 0;
        while (true)
        {
            int izq = 2 * i + 1;
            int der = 2 * i + 2;
            int menor = i;

            if (izq < monticulo.Count && monticulo[izq].costoAcumulado < monticulo[menor].costoAcumulado)
                menor = izq;
            if (der < monticulo.Count && monticulo[der].costoAcumulado < monticulo[menor].costoAcumulado)
                menor = der;

            if (menor == i) break;

            Nodo temp = monticulo[i];
            monticulo[i] = monticulo[menor];
            monticulo[menor] = temp;
            i = menor;
        }

        return raiz;
    }
}