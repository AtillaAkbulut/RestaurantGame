using UnityEngine;

public class RestaurantTableRegistry : MonoBehaviour
{
    [SerializeField] private RestaurantTable[] tables;

    public RestaurantTable FindBestAvailableTable(Vector3 position)
    {
        RestaurantTable bestCleanTable = null;
        float closestCleanDistance = float.MaxValue;

        RestaurantTable bestDirtyTable = null;
        float closestDirtyDistance = float.MaxValue;

        foreach (RestaurantTable table in tables)
        {
            if (table == null)
                continue;

            if (!table.IsAvailable)
                continue;

            float distance = Vector3.Distance(
                position,
                table.ApproachPoint.position
            );

            if (!table.IsDirty)
            {
                if (distance < closestCleanDistance)
                {
                    closestCleanDistance = distance;
                    bestCleanTable = table;
                }
            }
            else
            {
                if (distance < closestDirtyDistance)
                {
                    closestDirtyDistance = distance;
                    bestDirtyTable = table;
                }
            }
        }

        // Clean masa varsa dirty'ye hiç bakma.
        if (bestCleanTable != null)
            return bestCleanTable;

        // Clean kalmadýysa dirty kullanýlabilir.
        return bestDirtyTable;
    }
}