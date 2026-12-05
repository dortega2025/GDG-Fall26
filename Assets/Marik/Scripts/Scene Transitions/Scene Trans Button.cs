using UnityEngine;
using UnityEngine.UI;

public class SceneTransButton : MonoBehaviour
{
    [SerializeField] private SceneTransition transition;
    [SerializeField] private Button myButton;

    private void Start()
    {
        myButton.onClick.AddListener(Pressed);
    }

    public void Pressed()
    {
        transition.StartLoad();
    }
}
