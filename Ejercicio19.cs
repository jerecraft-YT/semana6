using System.Collections.Generic;
using UnityEngine;

public class Ejercicio19 : MonoBehaviour
{
    /*
     * (1p) 19 Mostrar estado de enemigos desde la colección
     Dado un array o lista de enemigos, muestra la vida de cada uno accediendo manualmente por índice.
     */
    public Enemy enemigo1;
    public Enemy enemigo2;
    public Enemy enemigo3;

    public List<Enemy> enemigos = new List<Enemy>();

    void Start()
    {
        enemigos.Add(enemigo1);
        enemigos.Add(enemigo2);
        enemigos.Add(enemigo3);

        mostrarvida(0);
        mostrarvida(1);
        mostrarvida(2);
    }

    void mostrarvida(int pos)
    {
        print(enemigos[pos].vida);
    }
}
