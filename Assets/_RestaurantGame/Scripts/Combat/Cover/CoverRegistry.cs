using System.Collections.Generic;
using UnityEngine;

public class CoverRegistry : MonoBehaviour
{
    private readonly List<CoverPoint> coverPoints = new();

    public IReadOnlyList<CoverPoint> CoverPoints =>
        coverPoints;

    public void Register(CoverPoint coverPoint)
    {
        if (coverPoint == null)
            return;

        if (coverPoints.Contains(coverPoint))
            return;

        coverPoints.Add(coverPoint);
    }

    public void Unregister(CoverPoint coverPoint)
    {
        if (coverPoint == null)
            return;

        coverPoints.Remove(coverPoint);
    }

    public CoverPoint FindClosestAvailable(
        Vector3 position)
    {
        CoverPoint best = null;
        float bestDistance = float.MaxValue;

        foreach (CoverPoint point in coverPoints)
        {
            if (point == null)
                continue;

            if (point.IsOccupied)
                continue;

            float distance =
                Vector3.SqrMagnitude(
                    point.Position - position
                );

            if (distance >= bestDistance)
                continue;

            bestDistance = distance;
            best = point;
        }

        return best;
    }

    private float ScoreCoverPoint(
    CoverPoint point,
    Vector3 enemyPosition,
    Vector3 targetPosition)
    {
        float score = 0f;

        float enemyDistance =
            Vector3.Distance(
                enemyPosition,
                point.Position
            );

        score -= enemyDistance;

        float targetDistance =
            Vector3.Distance(
                targetPosition,
                point.Position
            );

        if (targetDistance < 2.5f)
            score -= 100f;

        if (targetDistance >= 3f &&
            targetDistance <= 9f)
        {
            score += 10f;
        }

        if (ProvidesCover(point, targetPosition))
            score += 50f;
        else
            score -= 100f;

        return score;
    }

    private bool ProvidesCover(
    CoverPoint point,
    Vector3 targetPosition)
    {
        Vector3 origin =
            point.Position + Vector3.up * 1f;

        Vector3 targetPoint =
            targetPosition + Vector3.up * 1f;

        Vector3 direction =
            targetPoint - origin;

        float distance =
            direction.magnitude;

        if (distance <= 0.001f)
            return false;

        direction.Normalize();

        RaycastHit[] hits =
            Physics.RaycastAll(
                origin,
                direction,
                distance,
                ~0,
                QueryTriggerInteraction.Ignore
            );

        System.Array.Sort(
            hits,
            (a, b) =>
                a.distance.CompareTo(b.distance)
        );

        foreach (RaycastHit hit in hits)
        {
            // Cover point'in bulunduðu table hierarchy'sini
            // özel olarak ignore ETMÝYORUZ.
            // Çünkü masanýn gerçekten ray'i kesmesini istiyoruz.

            HealthComponent health =
                hit.collider
                    .GetComponentInParent<HealthComponent>();

            if (health != null)
            {
                // Ýlk damageable target'a kadar hiçbir environment
                // engeli çýkmadýysa cover saðlamýyor.
                return false;
            }

            // Ýlk gerçek obstacle environment ise cover var.
            return true;
        }

        return false;
    }
    public CoverPoint FindBestCover(
    EnemyController enemy,
    Transform target)
    {
        if (enemy == null || target == null)
            return null;

        CoverPoint bestPoint = null;
        float bestScore = float.MinValue;

        foreach (CoverPoint point in coverPoints)
        {
            if (point == null)
                continue;

            if (point.IsOccupied)
                continue;

            float score = ScoreCoverPoint(
                point,
                enemy.transform.position,
                target.position
            );

            if (score <= bestScore)
                continue;

            bestScore = score;
            bestPoint = point;
        }

        return bestPoint;
    }
}