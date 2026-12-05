using System.Reflection.Metadata.Ecma335;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnPlayer : MonoBehaviour
{
    [SerializeField] private GameObject body;
    [SerializeField] private GameObject weapon;
    [SerializeField] private GameObject camera;
    [SerializeField] private GameObject cameraControl;
    [SerializeField] private bool dontMakeCamera;
    [SerializeField] private bool dontConnectPlayerToCamera;
    [SerializeField] private bool useCharSelcInfoAnyway;

    void Awake()
    {
        GameObject cameraObj = null;
        GameObject cameraControlObj = null;
        if (!dontMakeCamera)
        {
            cameraObj = Instantiate(camera);
            cameraControlObj = Instantiate(cameraControl);
        } 

        GameObject player = null;
        CharacterSelectionInfo infoHolder = GetComponent<CharacterSelectionInfo>();
        if (body == null || useCharSelcInfoAnyway) player = SpawnPlayerNow(infoHolder.GetChosen()[0], infoHolder.GetChosen()[1]);
        else player = SpawnPlayerNow(body, weapon);

        if (player == null) return;

        if (!dontConnectPlayerToCamera)
        {
            cameraControlObj.GetComponent<CinemachineCamera>().Follow = player.transform;
        }
    }

    public GameObject SpawnPlayerNow(GameObject body, GameObject gunP)
    {
        GameObject player = Instantiate(body, transform.position, transform.rotation);
        GameObject gun = Instantiate(gunP, player.transform);
        player.GetComponent<PlayerBase>().SetWeapon(gun); 
        if (player == null) Debug.Log("Player Creation Failed");
        return player;
    }


}
