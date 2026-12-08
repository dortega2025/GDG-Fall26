using UnityEngine;

public class Firework : MonoBehaviour
{
    [SerializeField] float flightSpeed;
    [SerializeField] float timeTillBoom;
    [SerializeField] GameObject explotionFx;
    [SerializeField] GameObject exhaust;
    [SerializeField] AudioSource startSound;
    [SerializeField] AudioSource explotionSound;
    private float timeBetweenExahaust = 1;
    private float currExahaustTime;

    void Start()
    {
        timeTillBoom += Random.Range(-6, 6);
        if (startSound != null) {startSound.Play();}
        GetComponent<Rigidbody2D>().AddForceY(Random.Range(flightSpeed - 4, flightSpeed + 4), ForceMode2D.Impulse);
    }

    void FixedUpdate()
    {
        if (timeTillBoom > 0)
        {
            timeTillBoom--;
        }
        else if (GetComponent<SpriteRenderer>().sprite != null)
        {
            GetComponent<SpriteRenderer>().sprite = null;
            GetComponent<Rigidbody2D>().linearVelocityY = 0;
            GameObject boom = Instantiate(explotionFx,transform.position, transform.rotation);
            boom.transform.SetParent(transform);
            if (explotionSound != null) {explotionSound.Play();}
        }

        if (currExahaustTime > 0)
        {
            currExahaustTime--;
        }
        else if (timeTillBoom > 0)
        {
            currExahaustTime = timeBetweenExahaust;
            GameObject smoke = Instantiate(exhaust, transform);
            smoke.transform.localPosition = new Vector3(0, -1f, 0);
        }
    }
}
