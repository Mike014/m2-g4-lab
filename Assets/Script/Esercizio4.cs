using UnityEngine;

public class Esercizio4 : MonoBehaviour
{
    [SerializeField] private int startNumber;
    [SerializeField] private int amount; 

    void Start()
    {
        // Stampa il numero di partenza + 'amount' numeri successivi
        // Esempio: start=5, amount=3 -> 5,6,7,8
        for (int i = 0; i <= amount; i++)
        {
            Debug.Log(startNumber + i);
        }
    }
}