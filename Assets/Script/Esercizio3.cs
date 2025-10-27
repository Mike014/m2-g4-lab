using UnityEngine;

public class Esercizio3 : MonoBehaviour
{
    [SerializeField] private int max = 30;  // imposta da Inspector, l'esercizio richiede che il valore sia 30 di default

    void Start()
    {
        for (int i = 1; i < max; i++)   // finché i è minore del numero impostato
        {
            if (i % 3 == 0 && i % 5 == 0)
            {
                Debug.Log("FizzBuzz");
            }
            else if (i % 3 == 0)
            {
                Debug.Log("Fizz");
            }
            else if (i % 5 == 0)
            {
                Debug.Log("Buzz");
            }
            else if (i == max - 1)
            {
                Debug.Log("End");
            }
            else
            {
                Debug.Log(i);
            }
        }
    }
}