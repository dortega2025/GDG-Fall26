using TMPro;
using UnityEngine;

public class DeathMessage : MonoBehaviour
{
    [SerializeField] private string[] possibleMessages;
    void Start()
    {
        string message;
        try
        {
            message = possibleMessages[Random.Range(0, possibleMessages.Length-1)];
        }
        catch
        {
           message = "Chud"; 
        }
        GetComponent<TMP_Text>().text = message;
    }
}
