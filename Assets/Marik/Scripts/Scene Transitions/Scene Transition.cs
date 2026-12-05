using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    bool isLoading = false;
    [SerializeField] private bool loadingScreenIn;
    [SerializeField] private GameObject loadScreenIn;
    [SerializeField] private GameObject loadScreenOutInNotPrefab;
    [SerializeField] private GameObject loadScreenOut;
    [SerializeField] private float timeBeforeNext;
    [SerializeField] private int sceneNum;
    private Canvas UIObject;
    
    private GameObject loadScreenObj;
    void Awake()
    {
        UIObject = FindAnyObjectByType<Canvas>();
        if (isLoading)
        {
            if (loadScreenOut != null && !loadScreenOutInNotPrefab) loadScreenObj = Instantiate(loadScreenOut, UIObject.transform);
        }
    }

    public void StartLoad(int scene = -1, float Time = -1, GameObject loadScreen = null)
    {
        if (!isLoading)
        {
            if (Time != -1) timeBeforeNext = Time;
            if (loadScreen != null) loadScreenIn = loadScreen;
            if (scene != -1) sceneNum = scene;

            if (loadScreenIn != null) loadScreenObj = Instantiate(loadScreenIn, UIObject.transform);
            isLoading = true;
        }
    }

    void FixedUpdate()
    {
        if (isLoading || !loadingScreenIn)
        {
            timeBeforeNext--;
            if (timeBeforeNext <= 0)
            {
                if (loadingScreenIn)
                {
                    SceneManager.LoadScene(sceneNum);
                }
                else
                {
                    isLoading = false;
                    if (loadScreenObj != null) Destroy(loadScreenObj);
                    Destroy(gameObject);
                }
            }
        }
    }
}
