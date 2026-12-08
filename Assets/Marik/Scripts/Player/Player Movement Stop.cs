using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovementStop : MonoBehaviour

{
    [SerializeField] float speed;
    private GameObject player;
    private Rigidbody2D playerRigBod;
    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        playerRigBod = player.GetComponent<Rigidbody2D>();
        player.GetComponent<PlayerBase>().InintMovePause();
    }

    void FixedUpdate()
    {
        playerRigBod.linearVelocityX = speed;
    }

    void OnDestroy()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        player.GetComponent<PlayerBase>().UnpauseMovement();
    }

}
