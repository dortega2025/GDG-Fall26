using System;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class MRoomCreationControl : MonoBehaviour
{
    [SerializeField] string[] possibleZones;
    [Header("Possible Rooms in Each Zone")]
    [SerializeField] GameObject[] zone1Options;
    [SerializeField] GameObject[] zone2Options;
    [SerializeField] GameObject[] zone3Options;
    [SerializeField] GameObject[] zone4Options;
    [SerializeField] GameObject[] zone5Options;
    [SerializeField] int numberOfZoneOptions; //Please number of arrays between this and the above header

    [Header("Other Rooms")]
    [SerializeField] GameObject[] startRooms; //Put in same order as zones list
    [SerializeField] GameObject[] transHalls; //Put in same order as zones list
    [SerializeField] GameObject[] bossRooms; //Put in same order as zones list
    [SerializeField] GameObject[] endRooms; //Put in same order as zones list

    [Header("Game Options")]
    [SerializeField] bool uniqueRoomsSpawnsOnly;
    [SerializeField] int zonesPerGame;
    [SerializeField] int roomsPerZone;

    [Header("Debug Shown Info")]
    [SerializeField] string[] chosenZones;
    [SerializeField] List<GameObject> roomOrder;
    [SerializeField] List<string> roomType;
    [SerializeField] int currentRoomIndex;
    [SerializeField] List<GameObject> currentlyActiveRooms;
    [SerializeField] Vector3 lastRoomEndpoint;

    ///
    private GameObject[][] zOptionsAll;

    
    void Start()
    {
        if (possibleZones.Length > numberOfZoneOptions) {Debug.Log("Warning!!! More zones exist in possibleZones than zone options arrays exist!!!");}

        lastRoomEndpoint = transform.position;

        currentRoomIndex = 0;

        BuildOptionsAllNestedArray();
        chosenZones = RandomizeArray(possibleZones);
        for(int roomIndex = 0; roomIndex < zonesPerGame; roomIndex++)
        {
            int zoneIndex = FindIndexInArray(chosenZones[roomIndex], possibleZones);
            GameObject[] relatedRoomsArray = zOptionsAll[zoneIndex];

            if (roomIndex == 0)
            {
                try {roomOrder.Add(startRooms[zoneIndex]);}
                catch {roomOrder.Add(startRooms[0]);}
                roomType.Add("Start");
            }

            float usedRoomSpace = 0;
            List<GameObject> possibleRooms = ArrayToList(RandomizeArray(relatedRoomsArray));

            GameObject[] backUpRoomsArray = new GameObject[possibleRooms.Count];
            possibleRooms.CopyTo(backUpRoomsArray, 0);

            while (usedRoomSpace < roomsPerZone)
            {
                int posRoomsNum = possibleRooms.Count;
                try
                {
                    int chosenRoomIndex;
                    GameObject chosenRoom;
                    if (posRoomsNum > 0)
                    {
                        chosenRoomIndex = UnityEngine.Random.Range(0, posRoomsNum);
                        chosenRoom = possibleRooms[chosenRoomIndex];
                        if (uniqueRoomsSpawnsOnly) {possibleRooms.RemoveAt(chosenRoomIndex);}
                    }
                    else
                    {
                        chosenRoomIndex = UnityEngine.Random.Range(0, backUpRoomsArray.Length);
                        chosenRoom = backUpRoomsArray[chosenRoomIndex];
                        Debug.Log("Backup room generation array accesed!!!");
                    }

                    roomOrder.Add(chosenRoom);
                    roomType.Add("Standered");
                    usedRoomSpace += chosenRoom.GetComponent<MRoomCode>().roomExistanceValue;
                }
                catch{Debug.Log("Something wierd happend when choosing room order. :/ \n It should be fine though.");}
            }

            //Adds final rooms of a Zone
            roomOrder.Add(bossRooms[zoneIndex]);
            roomType.Add("Boss");

            try {roomOrder.Add(transHalls[zoneIndex]);}
            catch {roomOrder.Add(transHalls[0]);}
            roomType.Add("Transhall");

            if (roomIndex == zoneIndex - 1)
            {
                //Adds finalrooms
                try {roomOrder.Add(endRooms[zoneIndex]);}
                catch {roomOrder.Add(endRooms[0]);}
                roomType.Add("Final");
            }
        }
        BuildNextZone();     
    }

    public void BuildNextZone()
    {
        string lastBuiltRoomType = null;
        while (lastBuiltRoomType != "Transhall" && lastBuiltRoomType != "Final")
        {
            GameObject newRoom = Instantiate(roomOrder[currentRoomIndex], lastRoomEndpoint, transform.rotation);
            lastBuiltRoomType = roomType[currentRoomIndex];
            lastRoomEndpoint = newRoom.GetComponent<MRoomCode>().roomEndPointObj.transform.position;
            currentlyActiveRooms.Add(newRoom);
            currentRoomIndex++;
            if (lastBuiltRoomType == "Transhall")
            {
                transform.position = lastRoomEndpoint + new Vector3(0, 5, 0);
                MTransHall hallCode = newRoom.transform.Find("TransHallControl").GetComponent<MTransHall>();
                if (hallCode != null) {hallCode.relatedGameObject = gameObject;}
            }
        }
    }

    public void DestroyLastZone()
    {
        for(int i = 0; i < currentlyActiveRooms.Count - 1; i++) //So it doesn't destroy the current transRoom
        {
            Destroy(currentlyActiveRooms[i]);
        }
    }

    private void BuildOptionsAllNestedArray()
    {
        zOptionsAll = new GameObject[numberOfZoneOptions][];
    
        zOptionsAll[0] = zone1Options;
        zOptionsAll[1] = zone2Options;
        zOptionsAll[2] = zone3Options;
        zOptionsAll[3] = zone4Options;
        zOptionsAll[4] = zone5Options;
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

        string[] outputArray = new string[zonesPerGame];
        for(int i = 0; i < zonesPerGame; i++)
        {
            outputArray[i] = tempArray[i];
        }
        return outputArray;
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

}
