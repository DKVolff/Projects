using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DoorManager : MonoBehaviour
{
    [SerializeField]
    Sprite openSprite;
    bool wasEntrance;
    bool onlyDoor;
    bool closed = true;
    [SerializeField]
    GameObject doors;
    [SerializeField]
    GameObject majors;
    [SerializeField]
    GameObject fixedEnemies;
    [SerializeField]
    string openCondition; //E = kill all enemies that don't respawn, M = Major Upgrade collected, ME = Majors collected and Enemies killed
    [SerializeField]
    BoxCollider2D doorCollider;
    [SerializeField]
    bool randomRoom; //false = set room, true = random room
    [SerializeField]
    List<GameObject> possibleRooms = new List<GameObject>();
    [SerializeField]
    List<GameObject> upgradeRooms = new List<GameObject>();
    //[SerializeField]
    //List<GameObject> possibleFilteredRooms = new List<GameObject>();
    [SerializeField]
    GameObject nextRoom;
    [SerializeField]
    string nextDoorFacing; //U D L R Up Down Left Right
    [SerializeField]
    string doorFacing; //U D L R Up Down Left Right
    List<GameObject> possibleDoors = new List<GameObject>();
    SpriteRenderer sr;
    PlayerMovement player;
    [SerializeField]
    LoadAllPossibleRooms allRooms;
    public static bool transitioning = false;

    // Start is called before the first frame update
    void Start()
    {
        allRooms = GameObject.Find("AllRooms").GetComponent<LoadAllPossibleRooms>();
        player = GameObject.Find("Player").GetComponent<PlayerMovement>();
        if (doors.transform.childCount == 1)
        {
            onlyDoor = true;
        }
        sr = this.GetComponent<SpriteRenderer>();
        switch (nextDoorFacing)
        {
            case "U":
                possibleRooms = allRooms.GetComponent<LoadAllPossibleRooms>().FilterPossibleRooms(allRooms.possibleRoomsU);
                break;
            case "D":
                possibleRooms = allRooms.GetComponent<LoadAllPossibleRooms>().FilterPossibleRooms(allRooms.possibleRoomsD);
                break;
            case "L":
                possibleRooms = allRooms.GetComponent<LoadAllPossibleRooms>().FilterPossibleRooms(allRooms.possibleRoomsL);
                break;
            case "R":
                possibleRooms = allRooms.GetComponent<LoadAllPossibleRooms>().FilterPossibleRooms(allRooms.possibleRoomsR);
                break;
            default:
                break;
        }
        for (int i = 0; i < possibleRooms.Count; i++)
        {
            if(possibleRooms[i].name == transform.parent.parent.name)
            {
                possibleRooms.RemoveAt(i);
            }
        }
        if (possibleRooms.Count > 0)
        {

            if (player.roomsTillUpgrade <= 0)
            {

                foreach (GameObject room in possibleRooms)
                {
                    if (room.GetComponent<RoomController>().hasUpgrade)
                    {
                        upgradeRooms.Add(room);

                    }
                }
                if (upgradeRooms.Count == 0)
                {
                    var newRoom = possibleRooms[Random.Range(0, possibleRooms.Count)];
                    nextRoom = newRoom;
                }
                else
                {

                    var newRoom = upgradeRooms[Random.Range(0, upgradeRooms.Count)];
                    nextRoom = newRoom;


                }
            }
            else
            {
                var newRoom = possibleRooms[Random.Range(0, possibleRooms.Count)];
                nextRoom = newRoom;
            }

        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {


        if (closed)
        {
            if (string.IsNullOrEmpty(openCondition))
            {
                //Se não tiver condições
                if (onlyDoor)
                {
                    OpenDoor();
                    //Abrir se for a unica porta
                }
                if (!wasEntrance && !onlyDoor)
                {
                    //Abrir se não for unica porta mas não foi a entrada
                    OpenDoor();
                }
                //Se não tiver condições e não for a unica porta, manter fechada.
            }
            if (openCondition == "M")
            {
                //SE a condição for um item MAJOR
                if (majors.transform.childCount == 0)
                {
                    //Se ja tiver coletado 
                    if (!wasEntrance && !onlyDoor)
                    {
                        //Se não foi por onde o player entrou e não for a unica porta, abrir
                        OpenDoor();
                    }
                    if (onlyDoor)
                    {
                        //Tanto faz se o player entrou ou não, se for a unica porta é pra abrir.
                        OpenDoor();
                    }

                }
            }
            if (openCondition == "E")
            {
                //SE a condição for matar Inimigos
                if (fixedEnemies.transform.childCount == 0)
                {
                    //Se ja tiver matado 
                    if (!wasEntrance && !onlyDoor)
                    {
                        //Se não foi por onde o player entrou e não for a unica porta, abrir
                        OpenDoor();
                    }
                    if (onlyDoor)
                    {

                        //Tanto faz se o player entrou ou não, se for a unica porta é pra abrir.
                        OpenDoor();

                    }

                }
            }
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            player.Walljumpable(false);
            player.roomsTillUpgrade--;
            if (nextRoom.GetComponent<RoomController>().hasUpgrade)
            {
                if(player.roomsTillUpgrade <= 0)
                {
                    player.roomsTillUpgrade = 0;
                }
                player.roomsTillUpgrade += 5;
            }
            transitioning = true;

            GameStateScript.transitionTime = .15f;

            player.roomsCleared++;

            player.trailRenderer.emitting = false;
            player.scoreboard += 100 * player.difficulty;
            player.scoreForTime += 100 * player.difficulty;
            foreach (Transform child in player.extraStuff.transform)
            {
                Destroy(child);
            }
            
            var newRoom = Instantiate(nextRoom);
            foreach (Transform door in newRoom.GetComponent<RoomController>().doorList.transform)
            {
                if (door.gameObject.GetComponent<DoorManager>().nextDoorFacing == doorFacing)
                {
                    possibleDoors.Add(door.gameObject);
                }
            }
            collision.gameObject.transform.SetParent(this.gameObject.transform);
            var selectedDoor = possibleDoors[Random.Range(0, possibleDoors.Count)];
            this.transform.position = selectedDoor.transform.position;
            selectedDoor.GetComponent<DoorManager>().wasEntrance = true;

            collision.gameObject.transform.SetParent(null);
            switch (doorFacing)
            {
                case "U":
                    collision.transform.position = new Vector2(collision.transform.position.x, collision.transform.position.y - 1.24f);
                    break;
                case "D":
                    collision.transform.position = new Vector2(collision.transform.position.x, collision.transform.position.y + 1.24f);
                    break;
                case "L":
                    collision.transform.position = new Vector2(collision.transform.position.x + 1.24f, collision.transform.position.y);
                    break;
                case "R":
                    collision.transform.position = new Vector2(collision.transform.position.x - 1.24f, collision.transform.position.y);
                    break;
                default:
                    break;
            }

            Destroy(transform.parent.parent.gameObject);
        }
    }

    public void OpenDoor()
    {
        this.gameObject.tag = "Untagged";
        switch (doorFacing)
        {
            case "U":
                this.transform.position = new Vector2(this.transform.position.x, this.transform.position.y - 0.64f);
                break;
            case "D":
                this.transform.position = new Vector2(this.transform.position.x, this.transform.position.y + 0.64f);
                break;
            case "L":
                this.transform.position = new Vector2(this.transform.position.x + 0.64f, this.transform.position.y);
                break;
            case "R":
                this.transform.position = new Vector2(this.transform.position.x - 0.64f, this.transform.position.y);
                break;
            default:
                break;

        }
        doorCollider.isTrigger = true;
        sr.sprite = openSprite;
        closed = false;
    }
}
