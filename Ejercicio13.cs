using UnityEngine;

public class Ejercicio13 : MonoBehaviour
{
    /*
     * (1p) 13 Intercambiar valores
    Intercambia los valores de la posición 0 y 2 de un array.
    */
    int[] numeros = new int[5] { 3, 2, 1, 4, 5 };

    void Start()
    {
        intercambiar(0,2);
    }

    void intercambiar(int pos1, int pos2)
    {
        int prevNum = numeros[pos1];

        numeros[pos1] = numeros[pos2];

        numeros[pos2] = prevNum;
    }
}
