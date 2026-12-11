using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ActiveEnemies", menuName = "Runtime Sets/Enemy Runtime Set")]
public class EnemyRuntimeSet : ScriptableObject
{
    private readonly List<DirtyEnemy> items = new List<DirtyEnemy>();

    public int Count => items.Count;

    public void Add(DirtyEnemy enemy)
    {
        if (enemy == null) return;
        if (!items.Contains(enemy))
        {
            items.Add(enemy);
        }
    }

    public void Remove(DirtyEnemy enemy)
    {
        if (enemy == null) return;
        items.Remove(enemy);
    }

    public void CopyTo(List<DirtyEnemy> destination)
    {
        if (destination == null) return;
        destination.Clear();
        destination.AddRange(items);
    }

    public void Clear()
    {
        items.Clear();
    }
}
