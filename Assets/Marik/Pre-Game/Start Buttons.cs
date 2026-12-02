using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartFromSelectButton : MonoBehaviour
{
    [SerializeField] string mainSceneName = "";

    [SerializeField] private Button myButton;

    private void Start()
    {
        myButton.onClick.AddListener(StartGame);
    }

    public void StartGame()
    {
        GameObject[] arr = GetComponent<CharacterSelectionInfo>().GetChosen();
        if(arr[0] == null || arr[1] == null) {Fail(); return;}

        Succsses();
    }

    private void Succsses()
    {
        if (mainSceneName != "") SceneManager.LoadScene(mainSceneName);
        else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    private void Fail()
    {
        
    }
}
