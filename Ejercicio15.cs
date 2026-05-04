using UnityEngine;

public class Ejercicio15 : MonoBehaviour
{
    /*
    (1p) 15 Validación simple
    Verifica si el elemento en la posición 1 de una lista es igual a un valor específico.
    */
    int numeroBuscar = 0;
    int[] numeros = new int[5] {20,70,39,40,60};

    void Start()
    {
        print((numeros[0] == numeroBuscar ? "el numero es igual" : "no es igual"));
    }
}
