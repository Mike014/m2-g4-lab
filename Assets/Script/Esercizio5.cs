using UnityEngine;

public class Esercizio5 : MonoBehaviour
{
    [Header("Parametri")]
    [SerializeField] private int numberToFind = 10;   // numero da cercare
    [SerializeField] private int arraySize    = 20;   // dimensione dell'array
    [SerializeField] private int numberOffset = 3;    // EXTRA: ampiezza +/- intorno a numberToFind

    // opzionale: per vedere i valori generati nell'Inspector
    [SerializeField, Tooltip("Solo per debug/visualizzazione")] 
    private int[] values;

    void Start()
    {
        // Sicurezza su input
        if (arraySize < 1) arraySize = 1;
        if (numberOffset < 0) numberOffset = 0;

        values = new int[arraySize];

        // Range di generazione: [numberToFind - offset, numberToFind + offset]
        int min = numberToFind - numberOffset;
        int max = numberToFind + numberOffset;

        for (int i = 0; i < values.Length; i++)
        {
            // Per gli interi, Random.Range ha max ESCLUSO, quindi +1 per includerlo
            values[i] = Random.Range(min, max + 1);

            // Log dell'iterazione
            if (values[i] == numberToFind)
                Debug.Log($"Found (index {i}, value {values[i]})");
            else
                Debug.Log("Not Found");
        }

        Debug.Log("Iterations Finished");
    }

    // Qualche guardrail se cambi i valori da Inspector
    void OnValidate()
    {
        if (arraySize < 1) arraySize = 1;
        if (numberOffset < 0) numberOffset = 0;
    }
}
