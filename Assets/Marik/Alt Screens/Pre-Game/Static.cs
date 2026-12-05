using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelectionInfo : MonoBehaviour
{
    static private GameObject chosenCharacter = null;
    static private GameObject chosenGun = null;

    public void SetChosenCharacter(GameObject nchar) {chosenCharacter = nchar;}
    public void SetChosenGun(GameObject ngun) {chosenGun = ngun;}
    void Awake()
    {
        if (SceneManager.GetActiveScene().name == "Selection Scene")
        {
            chosenCharacter = null;
            chosenGun = null;
        }
    }
    public GameObject[] GetChosen()
    {
        GameObject[] arr = new GameObject[2];
        arr[0] = chosenCharacter;
        arr[1] = chosenGun;
        return arr;
    }
}