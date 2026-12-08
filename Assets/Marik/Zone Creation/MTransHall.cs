using Unity.VisualScripting;
using UnityEngine;

public class MTransHall : MonoBehaviour
{
    //[SerializeField] public GameObject roomCreator;
    [SerializeField] public GameObject relatedGameObject;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            NewLevelCreator control = relatedGameObject.GetComponent<NewLevelCreator>();
            if (control == null) {return;}

            control.PlayNextZoneMusic();

            control.DestroyLastZone();
            control.BuildNextZone();

            Destroy(gameObject);
        }
    }
}
