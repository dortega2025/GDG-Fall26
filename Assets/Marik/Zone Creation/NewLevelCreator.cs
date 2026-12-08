using System;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using UnityEngine.UIElements;
using System.Data.Common;

public class NewLevelCreator : MonoBehaviour
{
    public enum Zones{Default, FT_Compound, Haunted_Dungeon, Devon, Danial}; //Replace your name with your zone's name
    public enum RoomTypes{Standered, Extra, Boss, Start, TransHall, End, Default, ZoneStart};
    [SerializeField] Zones[] possibleZones;
    [Header("Shards")]
    [SerializeField] private GameObject[] zoneInfoShardObjs;
    private List<GameObject> allNormalRooms;
    private List<GameObject> allStartRooms; 
    private List<GameObject> allZonesStartRooms; 
    private List<GameObject> allTransHalls; 
    private List<GameObject> allBossRooms; 
    private List<GameObject> allEndRooms; 

    [Header("Game Options")]
    [SerializeField] private bool uniqueRoomsSpawnsOnly;
    [SerializeField] private int zonesPerGame;
    [SerializeField] private int roomsPerZone;

    [Header("Other")]
    [SerializeField] public GameObject zoneAudioSourceObject;
    public MusicPlayer zoneAudioSourceScript;

    [Header("Debug Shown Info")]
    [SerializeField] private Zones[] chosenZones;
    [SerializeField] private List<GameObject> roomOrder;
    [SerializeField] private List<RoomTypes> roomType;
    [SerializeField] private int currentRoomIndex;
    [SerializeField] private List<GameObject> currentlyActiveRooms;
    [SerializeField] private Vector3 lastRoomEndpoint;
    [SerializeField] private Dictionary<Zones, List<GameObject>> stdRoomsDict;
    [SerializeField] private Dictionary<Zones, GameObject> bossRoomsDict;
    [SerializeField] private Dictionary<Zones, GameObject> startRoomsDict;
    [SerializeField] private Dictionary<Zones, GameObject> endRoomsDict;
    [SerializeField] private Dictionary<Zones, GameObject> transHallsDict;
    [SerializeField] private Dictionary<Zones, GameObject> zoneStartsRoomsDict;
    [SerializeField] private Dictionary<Zones, AudioClip> zonesMusic;
    private bool needInitialBuild = true;

    
    void Start()
    {
        zoneAudioSourceScript = Instantiate(zoneAudioSourceObject).GetComponent<MusicPlayer>();

        allNormalRooms = new List<GameObject>();
        allStartRooms = new List<GameObject>(); 
        allTransHalls = new List<GameObject>(); 
        allBossRooms = new List<GameObject>(); 
        allEndRooms = new List<GameObject>(); 
        zonesMusic = new Dictionary<Zones, AudioClip>();
        ZoneShardInfoHandling();

        stdRoomsDict = CompileRoomsListToDict(allNormalRooms);
        bossRoomsDict = CompileSpecialRoomsListToDict(allBossRooms);
        startRoomsDict = CompileSpecialRoomsListToDict(allStartRooms);
        endRoomsDict = CompileSpecialRoomsListToDict(allEndRooms);
        transHallsDict = CompileSpecialRoomsListToDict(allTransHalls);

        lastRoomEndpoint = transform.position;

        currentRoomIndex = 0;

        chosenZones = new Zones[zonesPerGame];
        Zones[] randZones = RandomizeArray(possibleZones);
        List<Zones> randZonesL = ArrayToList(randZones);
        randZonesL.Remove(Zones.Default);
        randZones = randZonesL.ToArray();
        for(int i = 0; i < zonesPerGame; i++) {chosenZones[i] = randZones[i];}

        for(int currZoneNum = 0; currZoneNum < zonesPerGame; currZoneNum++)
        {
            Zones currentZone = chosenZones[currZoneNum];
            List<GameObject> relatedRoomsList = new List<GameObject>(stdRoomsDict[currentZone]); 

            if (currZoneNum == 0)
            {
                try {roomOrder.Add(startRoomsDict[currentZone]);}
                catch {roomOrder.Add(startRoomsDict[Zones.Default]);}
                roomType.Add(RoomTypes.Start);
            }

            float usedRoomSpace = 0;
            GameObject[] backUpRoomsArray = relatedRoomsList.ToArray();

            while (usedRoomSpace < roomsPerZone)
            {
                int posRoomsNum = relatedRoomsList.Count;
                try
                {
                    int chosenRoomIndex;
                    GameObject chosenRoom;
                    if (posRoomsNum > 0)
                    {
                        chosenRoomIndex = UnityEngine.Random.Range(0, posRoomsNum);
                        chosenRoom = relatedRoomsList[chosenRoomIndex];

                        if (usedRoomSpace == 0)
                        {
                            try
                            {
                                roomOrder.Add(zoneStartsRoomsDict[currentZone]);
                                roomType.Add(RoomTypes.ZoneStart);
                            }
                            catch
                            {
                                Debug.Log("No start rooms for a planned zone.");
                            }
                        } 
                        if (uniqueRoomsSpawnsOnly) {relatedRoomsList.RemoveAt(chosenRoomIndex);}
                    }
                    else
                    {
                        chosenRoomIndex = UnityEngine.Random.Range(0, backUpRoomsArray.Length);
                        chosenRoom = backUpRoomsArray[chosenRoomIndex];
                        Debug.Log("Backup room generation array accessed!!!");
                    }

                    MRoomCode roomSpecs = chosenRoom.GetComponent<MRoomCode>();
                    roomOrder.Add(chosenRoom);
                    roomType.Add(RoomTypes.Standered);
                    usedRoomSpace += roomSpecs.roomExistanceValue;

                    if (roomSpecs.forceSpawnThisRoomNext != null)
                    {
                        roomOrder.Add(roomSpecs.forceSpawnThisRoomNext);
                        roomType.Add(RoomTypes.Extra);
                    }
                }
                catch{Debug.Log("Something wierd happend when choosing room order. :/ \n It should be fine though.");}
            }

            //Adds final rooms of a Zone
            roomOrder.Add(bossRoomsDict[currentZone]);
            roomType.Add(RoomTypes.Boss);

            try {roomOrder.Add(transHallsDict[currentZone]);}
            catch {roomOrder.Add(transHallsDict[Zones.Default]);}
            roomType.Add(RoomTypes.TransHall);

            if (currZoneNum == zonesPerGame - 1)
            {
                //Adds finalroom
                try {roomOrder.Add(endRoomsDict[currentZone]);}
                catch {roomOrder.Add(endRoomsDict[Zones.Default]);}
                roomType.Add(RoomTypes.End);
            }
        }
        zoneAudioSourceScript.NextTrackStartNow(zonesMusic[chosenZones[0]]);
    }

    private void FirstConstruct()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.name = "Player";
            BuildNextZone(); 
            needInitialBuild = false;
        }
          
    }

    void Update()
    {
        if (needInitialBuild) FirstConstruct();
    }

    Dictionary<Zones, List<GameObject>> CompileRoomsListToDict(List<GameObject> roomsList)
    {
        Dictionary<Zones, List<GameObject>> tmpDict = new Dictionary<Zones, List<GameObject>>();
        foreach(GameObject obj in roomsList)
        {
            MRoomCode script = obj.GetComponent<MRoomCode>();
            Zones currZone = script.myZone;
            if (script.myType != RoomTypes.Standered) {Debug.Log("Warning!!! Non-standered room type in standered rooms loading!!!");}
            if (tmpDict.ContainsKey(currZone)){tmpDict[currZone].Add(obj);}
            else
            {
                tmpDict[currZone] = new List<GameObject>();
                tmpDict[currZone].Add(obj);
            }
        }
        return tmpDict;
    }

    Dictionary<Zones, GameObject> CompileSpecialRoomsListToDict(List<GameObject> roomsList)
    {
        Dictionary<Zones, GameObject> tmpDict = new Dictionary<Zones, GameObject>();
        foreach(GameObject obj in roomsList)
        {
            MRoomCode script = obj.GetComponent<MRoomCode>();
            Zones currZone = script.myZone;
            if (script.myType == RoomTypes.Standered) {Debug.Log("Warning!!! Standered room type in non-standered rooms loading!!!");}

            tmpDict[currZone] = obj;
        }
        return tmpDict;
    }

    public void BuildNextZone()
    {
        RoomTypes lastBuiltRoomType = RoomTypes.Default;
        while (lastBuiltRoomType != RoomTypes.TransHall && lastBuiltRoomType != RoomTypes.End)
        {
            GameObject newRoom = Instantiate(roomOrder[currentRoomIndex], lastRoomEndpoint, transform.rotation);
            lastBuiltRoomType = roomType[currentRoomIndex];
            lastRoomEndpoint = newRoom.GetComponent<MRoomCode>().roomEndPointObj.transform.position;
            currentlyActiveRooms.Add(newRoom);
            currentRoomIndex++;

            if (lastBuiltRoomType == RoomTypes.TransHall)
            {
                transform.position = lastRoomEndpoint + new Vector3(0, 5, 0);
                MTransHall hallCode = newRoom.GetComponentInChildren<MTransHall>();
                if (hallCode != null) {hallCode.relatedGameObject = gameObject;}
            }

            if (lastBuiltRoomType == RoomTypes.End)
            {
                FindAnyObjectByType<TimeKeepEx>().GetComponent<TimeKeepEx>().pauseTime = true;
            }
        }
    }

    public void PlayNextZoneMusic()
    {
        try
        {
            zoneAudioSourceScript.NextTrackStart(zonesMusic[roomOrder[currentRoomIndex+1].GetComponent<MRoomCode>().myZone]);
        }
        catch
        {
            zoneAudioSourceScript.NextTrackStart(null);
        }

        if (currentRoomIndex == roomOrder.Count() - 1)
        {
            zoneAudioSourceScript.Fade();
        }
    }

    public void DestroyLastZone()
    {
        for(int i = 0; i < currentlyActiveRooms.Count - 1; i++) //So it doesn't destroy the current transRoom
        {
            Destroy(currentlyActiveRooms[i]);
        }
    }

    private void ZoneShardInfoHandling()
    {
        foreach (GameObject prefab in zoneInfoShardObjs)
        {
            GameObject zoneObj = Instantiate(prefab);
            ZoneInfoShard zoneInfo = zoneObj.GetComponent<ZoneInfoShard>();
            foreach(GameObject obj in zoneInfo.standeredRooms)
            {
                allNormalRooms.Add(obj);
            }
            foreach(GameObject obj in zoneInfo.specialRooms)
            {
                switch (obj.GetComponent<MRoomCode>().myType)
                {
                    case RoomTypes.Boss:
                        allBossRooms.Add(obj);
                    break;
                    case RoomTypes.End:
                        allEndRooms.Add(obj);
                    break;
                    case RoomTypes.Start:
                        allStartRooms.Add(obj);
                    break;
                    case RoomTypes.TransHall:
                        allTransHalls.Add(obj);
                    break;
                    case RoomTypes.ZoneStart:
                        allZonesStartRooms.Add(obj);
                    break;
                }
            }
            zonesMusic[zoneInfo.myZone] = zoneInfo.zoneMusic; 
            Destroy(zoneObj);
        }
    }

    private int FindIndexInArray(string target, string[] array)
    {
        for(int i = 0; i < array.Length; i++)
        {
            if (array[i] == target)
            {
                return i;
            }
        }
        return -1;
    }

    private int FindIndexInArray(Zones target, Zones[] array)
    {
        for(int i = 0; i < array.Length; i++)
        {
            if (array[i] == target)
            {
                return i;
            }
        }
        return -1;
    }

    ////Arrays
    ///Randomization
    private GameObject[] RandomizeArray(GameObject[] inputArray)
    {
        int arrLength = inputArray.Length;
        GameObject[] tempArray = new GameObject[arrLength];
        inputArray.CopyTo(tempArray, 0);
        for(int i = 0; i < 10*arrLength; i++)
        {
            int rR1 = UnityEngine.Random.Range(0, arrLength);
            int rR2 = UnityEngine.Random.Range(0, arrLength);
            GameObject temp = tempArray[rR1];
            tempArray[rR1] = tempArray[rR2];
            tempArray[rR2] = temp;
        }
        return tempArray;
    }

    private string[] RandomizeArray(string[] inputArray)
    {
        int arrLength = inputArray.Length;
        string[] tempArray = new string[arrLength];
        inputArray.CopyTo(tempArray, 0);
        for(int i = 0; i < 10*arrLength; i++)
        {
            int rR1 = UnityEngine.Random.Range(0, arrLength);
            int rR2 = UnityEngine.Random.Range(0, arrLength);
            string temp = tempArray[rR1];
            tempArray[rR1] = tempArray[rR2];
            tempArray[rR2] = temp;
        }
        return tempArray;
    }
    
    private Zones[] RandomizeArray(Zones[] inputArray)
    {
        int arrLength = inputArray.Length;
        Zones[] tempArray = new Zones[arrLength];
        inputArray.CopyTo(tempArray, 0);
        for(int i = 0; i < 10*arrLength; i++)
        {
            int rR1 = UnityEngine.Random.Range(0, arrLength);
            int rR2 = UnityEngine.Random.Range(0, arrLength);
            Zones temp = tempArray[rR1];
            tempArray[rR1] = tempArray[rR2];
            tempArray[rR2] = temp;
        }
        return tempArray;
    }
    ///Other
    private List<GameObject> ArrayToList(GameObject[] inputArr)
    {
        List<GameObject> newList = new List<GameObject>();
        foreach (GameObject obj in inputArr)
        {
            newList.Add(obj);
        }
        return newList;
    }

    private List<Zones> ArrayToList(Zones[] inputArr)
    {
        List<Zones> newList = new List<Zones>();
        foreach (Zones zone in inputArr)
        {
            newList.Add(zone);
        }
        return newList;
    }

}
