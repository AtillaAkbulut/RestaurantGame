using System.Collections.Generic;
using UnityEngine;

public class CrimeEvidenceManager : MonoBehaviour
{
    private readonly HashSet<EnemyCorpseController>
        corpses = new();

    private readonly HashSet<BloodEvidence>
        bloodEvidence = new();

    public int CorpseCount => corpses.Count;
    public int BloodCount => bloodEvidence.Count;

    public int TotalEvidenceCount =>
        CorpseCount + BloodCount;

    public bool HasEvidence =>
        TotalEvidenceCount > 0;


    [ContextMenu("Debug Evidence")]
    private void DebugEvidence()
    {
        Debug.Log(
            $"Evidence | Corpse: {CorpseCount} | " +
            $"Blood: {BloodCount} | " +
            $"Total: {TotalEvidenceCount}"
        );
    }

    public void RegisterCorpse(
        EnemyCorpseController corpse)
    {
        if (corpse == null)
            return;

        corpses.Add(corpse);
    }

    public void UnregisterCorpse(
        EnemyCorpseController corpse)
    {
        if (corpse == null)
            return;

        corpses.Remove(corpse);
    }

    public void RegisterBlood(
        BloodEvidence blood)
    {
        if (blood == null)
            return;

        bloodEvidence.Add(blood);
    }

    public void UnregisterBlood(
        BloodEvidence blood)
    {
        if (blood == null)
            return;

        bloodEvidence.Remove(blood);
    }
}