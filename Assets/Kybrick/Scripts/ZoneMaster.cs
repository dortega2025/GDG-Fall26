using Mono.Cecil.Cil;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ZoneMaster : MonoBehaviour
{
    ///////
    [Header("LoadOrder")]
    [SerializeField] private int ZoneNumber;
    [SerializeReference] private GameObject StartRoom;//The prefab that will always go first
    [SerializeReference] private List<GameObject> LoadOrder = new List<GameObject>();// The order in which rooms are going to be placed
    private int LoadListCheck;
    ///////
    [Header("Prefabs")]
    [SerializeReference] private List<GameObject> Prefabs = new List<GameObject>();//Every possible room
    [SerializeReference] private GameObject Transition;
    [SerializeReference] private GameObject THEULTIMATEPLACEHOLDER;
    private int PrefabListCheck;
    ///////
    [Header("Collect from Prefab")]
    [SerializeReference] private List<string> Blacklist = new List<string>();// The Zones that are not allowed
    private int BlackListListCheck;
    [SerializeReference] private RoomCode Room;//The room 
    [SerializeReference] private GameObject RoomPrefab;//The prefab of the room you are collecting.
    [SerializeReference] private GameObject SpawnNextRoom;//The place to spawn the next room;
    [SerializeReference] private GameObject PlayerCheck;//The new place to wait and see if the player gets there 
    [SerializeReference] private TriggerBoss PlayerCheckCode;// if the player check is active
    private int RNG; 
    
    public void Awake()
    {
        LoadOrder.Add(StartRoom);
    for (int i = 0; i < ZoneNumber; i += 1)
    {
            RoomCode Hold = null;
            if (Prefabs.Any<GameObject>())
            {
                RNG = Random.Range(0, Prefabs.Count-1);
                RoomPrefab = Prefabs[RNG];
                 Hold = RoomPrefab.GetComponent<RoomCode>();
                
            }
            if (!Blacklist.Contains(Hold.Zone) && !Hold.BossRoom && !Hold.TranHall)//Checks if it is not a tran hall and not a boss room and not in the blacklist
            {
                Blacklist.Add(Hold.Zone);
                LoadOrder.Add(RoomPrefab);
                Prefabs.Remove(RoomPrefab);
                Room = Hold;
                Debug.Log(RoomPrefab.name + "Was added to list at position" + LoadOrder.Count);
             
                BossCheck();
                //Culling();
            }
            else
            {
                i -= 1;
            }       
            }
        }
    public void BossCheck()
    {
        foreach (GameObject room in Prefabs)//add the boss room
        { 
                Debug.Log("ActiveBoss Loop");
                GameObject BossRoom = room;
                RoomCode BossCode = BossRoom.GetComponent<RoomCode>();
                if (BossCode.Zone == Room.Zone && BossCode.BossRoom)
                {
                    LoadOrder.Add(room);
                    LoadOrder.Add(Transition);
                    Debug.Log(BossRoom.name + "Was added to list at position" + LoadOrder.Count);
                }
        }
    }
    public void Culling()
    {
        for(int o = 0; o < Prefabs.Count; o += 1)
        {
            GameObject CheckRoom = Prefabs[o];
            RoomCode CheckCode = CheckRoom.GetComponent<RoomCode>();
            if (Blacklist.Contains(CheckCode.Zone))
            {
                Debug.Log(CheckRoom.name + "Was Removed from Prefabs");
                Prefabs.Remove(Prefabs[o]);
            }
        }
    }

    public void Start()
    {
        GameObject Build;
        RoomCode Code=null;
        for( int u = 0; u < 5; u += 1)
        {
            if (LoadOrder.Count >0) 
            {
                Build = LoadOrder[u];

                if (u == 0)
                {
                    Instantiate(Build);
                    Build.transform.position = new Vector3(0, 0, 0);
                }
                else
                {
                    Instantiate(Build);
                    Build.transform.position = Code.EndRoom.transform.position;
                }

                Code = Build.GetComponent<RoomCode>();
                //LoadOrder.RemoveAt(0);
                SpawnNextRoom = Code.EndRoom;

            }
           
        }
    }
    //public void Update()
    //{
    //    if (LoadOrder.Any<GameObject>() == false)
    //    {
    //        //Destroy(gameObject);
    //    }
    //    //So we can reference the exact build made in this update
    //    GameObject Build = RoomPrefab;
    //    RoomCode Code = Room;
    //    GameObject Spawn = Code.EndRoom;
    //    //

    //    if (PlayerCheckCode!=null&&PlayerCheckCode.activated == true)
    //    {
    //        for (int i = 0; i < 3; i += 1)// first is next room, then boss, then tranHall
    //        {
    //            //Create The Saved prefab
    //            Instantiate(Build);
    //            Build.transform.position = Spawn.transform.position;//Move it to the right spot

    //            LoadOrder.RemoveAt(0);//Remove it from load Order

    //            //Set New Prefab
    //            RoomPrefab = LoadOrder[0];
    //            Room = RoomPrefab.GetComponent<RoomCode>();

    //            //set the holding references
    //            Build = RoomPrefab;
    //            Code = Room;
    //            Spawn = Code.EndRoom;

    //        }

    //        PlayerCheck = Code.PlayerCheck;
    //        PlayerCheckCode = PlayerCheck.GetComponent<TriggerBoss>();
    //    }
    //}
}
