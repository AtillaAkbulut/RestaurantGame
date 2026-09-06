using System.Collections.Generic;
using UnityEngine;

public class EnemyGroupCoordinator : MonoBehaviour
{
    private readonly List<EnemyController> members = new();

    public IReadOnlyList<EnemyController> Members => members;

    public void RegisterEnemy(
        EnemyController enemy
    )
    {
        if (enemy == null)
            return;

        if (members.Contains(enemy))
            return;

        members.Add(enemy);

        AssignRoles();
    }

    public void UnregisterEnemy(
        EnemyController enemy
    )
    {
        if (enemy == null)
            return;

        members.Remove(enemy);

        AssignRoles();
    }

    private void AssignRoles()
    {
        members.RemoveAll(enemy =>
            enemy == null ||
            enemy.CurrentState == EnemyState.Dead
        );

        int count = members.Count;

        if (count == 0)
            return;

        if (count == 1)
        {
            members[0].SetCombatRole(
                EnemyCombatRole.Advance
            );

            return;
        }

        if (count == 2)
        {
            members[0].SetCombatRole(
                EnemyCombatRole.Cover
            );

            members[1].SetCombatRole(
                EnemyCombatRole.Advance
            );

            return;
        }

        // 3 veya daha fazla enemy
        members[0].SetCombatRole(
            EnemyCombatRole.Cover
        );

        members[1].SetCombatRole(
            EnemyCombatRole.Cover
        );

        members[2].SetCombatRole(
            EnemyCombatRole.Advance
        );

        for (int i = 3; i < count; i++)
        {
            members[i].SetCombatRole(
                EnemyCombatRole.Hold
            );
        }
    }

    private void CleanupNullMembers()
    {
        members.RemoveAll(
            enemy => enemy == null
        );
    }
}