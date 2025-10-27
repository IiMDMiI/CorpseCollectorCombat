using System.Collections.Generic;
using UnityEngine;

public static class CollectionsExt
{
    public static T GetRandomElement<T>(this IList<T> list)
    {
        if (list == null || list.Count == 0)
            return default;

        return list[Random.Range(0, list.Count)];
    }
}
