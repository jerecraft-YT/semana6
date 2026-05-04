using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public List<string> nombres = new List<string>();
    string[] poderes = new string[5] {"blink","hook","angel guardian","boosters","micro misiles"};
    List<int> puntajes = new List<int>();
    public Player player;
    void Start()
    {
        puntajes.Add(0);
        nombres.Add("mounstruo 1");
        nombres.Add("mounstruo 2");
        nombres.Add("mounstruo 3");
        nombres.Add("mounstruo 4");
        
        /*
        nombres[0] = "firulais";
        nombres[1] = "piero";
        nombres[2] = "draco";
        nombres[3] = "mono";
        nombres[4] = "juan";
        */
        int randomIndexElement = Random.Range(0, puntajes.Count - 1);
        int randomIndexEnemy = Random.Range(0, nombres.Count - 1);
        print("la cantidad de elementos es: " +  puntajes.Count);
        print("un elemento al azar: " + puntajes[randomIndexElement]);
        print("un nombre al azar " + nombres[randomIndexEnemy]);
        
        for (int i = 0; i < poderes.Length; i++)
        {
            print(poderes[i]);
        }

        print(player.PlayerName);

        
    }
}
