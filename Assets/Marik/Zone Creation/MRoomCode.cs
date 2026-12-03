using Unity.VisualScripting;
using UnityEngine;

public class MRoomCode : MonoBehaviour
{
    [Header("Classification")]
    [SerializeField] public NewLevelCreator.Zones myZone;
    [SerializeField] public NewLevelCreator.RoomTypes myType;

    [Header("Construction")]
    [SerializeField] public GameObject roomEndPointObj;
    [SerializeField] public GameObject forceSpawnThisRoomNext;
    [SerializeField] public float roomExistanceValue = 1; 
}
