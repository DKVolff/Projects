using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class LoadAllPossibleRooms : MonoBehaviour
{
    public List<GameObject> possibleRoomsU = new List<GameObject>();
    public List<GameObject> possibleRoomsD = new List<GameObject>();
    public List<GameObject> possibleRoomsL = new List<GameObject>();
    public List<GameObject> possibleRoomsR = new List<GameObject>();
    public PlayerMovement player;

    // Start is called before the first frame update
    void OnEnable()
    {
        player = GameObject.Find("Player").GetComponent<PlayerMovement>();
        possibleRoomsU = Resources.LoadAll<GameObject>("Rooms/DoorBelow").ToList();
        possibleRoomsD = Resources.LoadAll<GameObject>("Rooms/DoorAbove").ToList();
        possibleRoomsL = Resources.LoadAll<GameObject>("Rooms/DoorOnRight").ToList();
        possibleRoomsR = Resources.LoadAll<GameObject>("Rooms/DoorOnLeft").ToList();

    }

    // Update is called once per frame

    public List<GameObject> FilterPossibleRooms(List<GameObject> roomList)
    {
        var listaFiltrada = new List<GameObject>(roomList);
        for (int i = 0; i < roomList.Count - 1; i++)
        {
            if (roomList[i].GetComponent<RoomController>().requiresDash && !player.hasDash)
            {
                roomList.RemoveAt(i);
                break;
            }
            if (roomList[i].GetComponent<RoomController>().requiresWalljump && !player.hasWalljump)
            {
                roomList.RemoveAt(i);
                break;
            }
            if (roomList[i].GetComponent<RoomController>().requiresFastFall && !player.hasFastFall)
            {
                roomList.RemoveAt(i);
                break;
            }
            if (roomList[i].GetComponent<RoomController>().requiresAttack && !player.hasAttack)
            {
                roomList.RemoveAt(i);
                break;
            }
            if (roomList[i].GetComponent<RoomController>().requiresPickup && !player.hasPickup)
            {
                roomList.RemoveAt(i);
            }
            if (roomList[i].GetComponent<RoomController>().requiredJumps > player.maxJumps)
            {
                roomList.RemoveAt(i);
                break;
            }
        }
        return roomList;
    }
}
