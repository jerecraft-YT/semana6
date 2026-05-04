using UnityEngine;

public class Ejercicio16 : MonoBehaviour
{
    public Enemy[] enemigos = new Enemy[3];

    void Start()
    {
        cambiarVida(0, 10);
        cambiarVida(1, 12);
        cambiarVida(2, 40);
    }

    void cambiarVida(int pos, int vida)
    {
        enemigos[pos].vida = vida;
    }
}
