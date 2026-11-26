using UnityEngine;

public class CharacterSelectionInfo : MonoBehaviour
{
    static private GameObject chosenCharacter;
    static private GameObject chosenGun;

    public void SetChosenCharacter(GameObject nchar) {chosenCharacter = nchar;}
    public void SetChosenGun(GameObject ngun) {chosenGun = ngun;}

    public GameObject[] GetChosen()
    {
        GameObject[] arr = new GameObject[2];
        arr[0] = chosenCharacter;
        arr[1] = chosenGun;
        return arr;
    }
}