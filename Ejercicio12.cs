using UnityEngine;

public class Ejercicio12 : MonoBehaviour
{
    /*
     * (1p) 12 Comparar extremos
    Verifica si el primer y último elemento de un array son iguales.
    */
    string[] datos = new string[3] {"buenas noches","hola","cincuenta"};

    void Start()
    {
        print(datos[0] == datos[datos.Length - 1] ? "son iguales" : "no son iguales");
    }
}
