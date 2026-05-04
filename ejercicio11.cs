using UnityEngine;

public class ejercicio11 : MonoBehaviour
{
    /*
    (1p) 11 Comparar dos posiciones
    Dado un array de 3 números, muestra cuál es mayor entre la posición 0 y la 1.
    */

    int[] numeros = new int[3] {20,7,40};

    void Start()
    {
        print("el numero mayor es el :" + numeros[numeros[0] > numeros[1] ? 0:1]);
    }
}
