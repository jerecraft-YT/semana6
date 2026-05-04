using System.Collections.Generic;
using UnityEngine;

public class Ejercicio18 : MonoBehaviour
{
    /*
    (1p) 18 Aplicar daño a enemigos específicos
    Dada una lista de enemigos, aplica daño manualmente a dos posiciones específicas usando un método Recibir Daño.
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

        restarVida(0, 10);
        restarVida(1, 12);
    }
    void restarVida(int pos, int daño)
    {
        enemigos[pos].vida -= daño;
    }
}
