using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tools/Input/keyMap")]
public class KeySpriteMap : ScriptableObject
{
    public KeySpritePair[] mappings;

    public Sprite GetSprite(KeyCode key)
    {
        foreach (var m in mappings)
        {
            if (m.key == key)
                return m.sprite;
        }
        return null;
    }
}

