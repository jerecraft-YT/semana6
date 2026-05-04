using System.Collections.Generic;
using UnityEngine;

public class Ejercicio20 : MonoBehaviour
{
    /*
     * (1p) 20 Comparar elementos dentro de la colección
    Dada una lista de enemigos, compara la vida de dos posiciones distintas y muestra cuál tiene mayor vida.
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

        comparacionVidas(0, 2);
    }

    void comparacionVidas(int pos1, int pos2)
    {
        print("el elemento con mayor vida es el: " + (enemigos[pos1].vida > enemigos[pos2].vida ? pos1 : pos2));
    }
}

