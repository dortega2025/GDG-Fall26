using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartFromSelectButton : MonoBehaviour
{

    [Header("Audio")]
    [SerializeField] private AudioSource clickedWorked;
    [SerializeField] private AudioSource clickedFailed;
    [Header("Other")]
    [SerializeField] private GameObject loadScreenIn;
    [SerializeField] string mainSceneName = "";

    [SerializeField] private Button myButton;
    private Canvas UIObject;
    private float countDown = -10;

    private void Start()
    {
        myButton.onClick.AddListener(StartGame);
        UIObject = FindAnyObjectByType<Canvas>();
    }

    public void StartGame()
    {
        GameObject[] arr = GetComponent<CharacterSelectionInfo>().GetChosen();
        if(arr[0] == null || arr[1] == null) {Fail(); return;}

        Succsses();
    }

    private void Succsses()
    {
        Instantiate(loadScreenIn, UIObject.transform);
        if (clickedWorked != null) {clickedWorked.Play();}
        countDown = 100;
    }

    private void Fail()
    {
        if (clickedFailed != null) {clickedFailed.Play();}
    }

    void FixedUpdate()
    {
        if (countDown > -5)
        {
            countDown--;
            if (countDown <= 0)
            {
                if (mainSceneName != "") SceneManager.LoadScene(mainSceneName);
                else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            }
        }
    }
}
