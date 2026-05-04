using System.Collections.Generic;
using UnityEngine;

public class Ejercicio17 : MonoBehaviour
{
    /*
    (1p) 17 Crear una lista de enemigos dinámica
    Crea una List<Enemy> y agrega al menos 3 enemigos con diferentes valores de vida usando metodos.
    */
    public Enemy enemigo1;
    public Enemy enemigo2;
    public Enemy enemigo3;

    List<Enemy> enemigos = new List<Enemy>();

    void Start()
    {
        enemigos.Add(enemigo1);
        enemigos.Add(enemigo2);
        enemigos.Add(enemigo3);

        cambiarVida(0, 10);
        cambiarVida(1, 12);
        cambiarVida(2, 40);

    }
    void cambiarVida(int pos, int vida)
    {
        enemigos[pos].vida = vida;
    }
}
