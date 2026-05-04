using UnityEngine;

public class Ejercicio14 : MonoBehaviour
{
    /*
     * (1p) 14 Mayor de tres
    Dado un array de 3 números, determina cuál es el mayor usando if.
    */
    int[] numeros = new int[] {10,20,75};

    void Start()
    {
        int numeroMayor1 = numeros[0] > numeros[1] ? numeros[0] : numeros[1];

        print("el numero mayor es: " + (numeroMayor1 > numeros[2] ? numeroMayor1 : numeros[2]));
    
    }
}
