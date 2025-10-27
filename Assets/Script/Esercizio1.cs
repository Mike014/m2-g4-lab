using UnityEngine;

public class Esercizio1 : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] int index;
    [SerializeField] int num;
    void Start()
    {
        while (index > 0)
        {
            num++;
            Debug.Log(num);
            index--;
        }
        ;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}


// Crea un while loop dove ad ogni ciclo incrementi di 1 la variabile num e la stampi in console,
// inoltre diminuisci il valore di index per ogni ciclo di 1, finchè index sarà maggiore di 0 il ciclo dovrà continuare il suo loop.
// Evita loop infiniti: usa un **contatore** o **aggiorna lo stato** nel corpo.

// while (index > 0) {
//     num++;                     // aggiorno stato
//     Debug.Log(num);            // stampo num
//     index--;                   // faccio avanzare la condizione
// }