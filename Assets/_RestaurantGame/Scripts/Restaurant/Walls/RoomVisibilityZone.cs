using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class RoomVisibilityZone : MonoBehaviour
{
    [Header("Room")]
    [SerializeField] private RoomDarknessOverlay darknessOverlay;

    public RoomDarknessOverlay DarknessOverlay => darknessOverlay;

    private BoxCollider zoneCollider;

    private void Awake()
    {
        zoneCollider = GetComponent<BoxCollider>();
    }

    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    public bool ContainsPosition(Vector3 worldPosition)
    {
        if (zoneCollider == null)
            return false;

        // Dünya koordinatýný collider'ýn local koordinatýna çevir.
        Vector3 localPosition =
            zoneCollider.transform.InverseTransformPoint(worldPosition);

        Vector3 offset = localPosition - zoneCollider.center;
        Vector3 halfSize = zoneCollider.size * 0.5f;

        return Mathf.Abs(offset.x) <= halfSize.x &&
               Mathf.Abs(offset.y) <= halfSize.y &&
               Mathf.Abs(offset.z) <= halfSize.z;
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        RoomVisibilityManager.Instance?.EnterRoom(this);
    }
}