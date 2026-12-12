using System.Collections.Generic;
using UnityEngine;

// Teaching example only. Keep the retained sprites bounded even during long captures.
public class MemoryLeakNoGC : MonoBehaviour
{
    [SerializeField] private Sprite _sprite;
    [SerializeField, Min(1)] private int limit = 10000;
    private readonly List<Sprite> sprites = new List<Sprite>();

    private void Update()
    {
        for (var i = 0; i < 100 && sprites.Count < limit; i++)
            sprites.Add(Instantiate(_sprite));
    }

    private void OnDestroy()
    {
        foreach (var sprite in sprites)
            Destroy(sprite);
        sprites.Clear();
    }
}
