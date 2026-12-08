using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MoveToSceneFromBullet : MonoBehaviour
{
    [SerializeField] GameObject loadScreen;
    [SerializeField] int sceneIndex;
    [SerializeField] float timeTillLoad;
    private bool loading = false;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (loading) return;
        if (collision.CompareTag("PBullet"))
        {
            loading = true;
            Instantiate(loadScreen, FindAnyObjectByType<Canvas>().transform);
        }
    }

    void FixedUpdate()
    {
        if (loading)
        {
            timeTillLoad--;
            if (timeTillLoad <= 0) SceneManager.LoadScene(sceneIndex);
        }
    }
}
