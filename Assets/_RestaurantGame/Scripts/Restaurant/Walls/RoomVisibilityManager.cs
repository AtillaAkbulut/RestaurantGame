using UnityEngine;

public class RoomVisibilityManager : MonoBehaviour
{
    public static RoomVisibilityManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private Transform player;

    [Header("Rooms")]
    [SerializeField] private RoomVisibilityZone[] rooms;

    [Header("Starting Room")]
    [SerializeField] private RoomVisibilityZone startingRoom;

    [Header("Detection")]
    [SerializeField] private float checkInterval = 0.1f;

    private RoomVisibilityZone currentRoom;
    private float checkTimer;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        foreach (RoomVisibilityZone room in rooms)
        {
            if (room == null || room.DarknessOverlay == null)
                continue;

            room.DarknessOverlay.SetDarknessImmediate(true);
        }

        if (startingRoom != null)
            EnterRoom(startingRoom);
    }

    private void Update()
    {
        if (player == null)
            return;

        checkTimer += Time.deltaTime;

        if (checkTimer < checkInterval)
            return;

        checkTimer = 0f;

        // Önce mevcut odada olup olmadýðýný kontrol et.
        if (currentRoom != null &&
            currentRoom.ContainsPosition(player.position))
        {
            return;
        }

        // Oyuncunun bulunduðu odayý bul.
        foreach (RoomVisibilityZone room in rooms)
        {
            if (room == null)
                continue;

            if (room.ContainsPosition(player.position))
            {
                EnterRoom(room);
                return;
            }
        }
    }

    public void EnterRoom(RoomVisibilityZone room)
    {
        if (room == null || currentRoom == room)
            return;

        currentRoom = room;

        foreach (RoomVisibilityZone otherRoom in rooms)
        {
            if (otherRoom == null ||
                otherRoom.DarknessOverlay == null)
                continue;

            bool shouldBeDark = otherRoom != currentRoom;

            otherRoom.DarknessOverlay.SetDarkness(shouldBeDark);
        }
    }
}