using UnityEngine;

public class Esercizio2 : MonoBehaviour
{
    // Start is called before the first frame update
    int[] numeri = new int[4] { 1, 2, 3, 4 }; // Array di 4 numeri con questi valori

    // Uso le variabili somma e prodotto per tenere traccia dell’iterazione.
    // In questo modo, mentre sto iterando sull’array. 
    // Sommo il valore precedente con quello successivo per aggiornare la somma,
    // Moltiplico il valore precedente con quello successivo per aggiornare il prodotto.
    int somma = 0;
    int prodotto = 1;
    void Start()
    {
        
        for (int i = 0; i < numeri.Length; i++)
        {
            Debug.Log($"Valore {numeri[i]}");
            somma += numeri[i];
            prodotto *= numeri[i];
            
            Debug.Log($"Somma = {somma}");
            Debug.Log($"Prodotto = {prodotto}");
        };
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

//  for (int i = 0; i < valori.Length; i++) {
//         valori[i] = i * 10;                 // scrittura
//         Debug.Log(valori[i]);    