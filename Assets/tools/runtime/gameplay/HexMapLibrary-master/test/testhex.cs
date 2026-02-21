using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Wunderwunsch.HexMapLibrary;
using Wunderwunsch.HexMapLibrary.Generic;
public class testhex : MonoBehaviour
{
    [SerializeField] private Vector2Int mapSize = new Vector2Int(11, 11);  
    [SerializeField] private GameObject tilePrefab = null; 
    private HexMap<int> hexMap; 

    void Start ()
    {
        hexMap = new HexMap<int>(HexMapBuilder.CreateRectangularShapedMap(mapSize), null); //creates a HexMap using one of the pre-defined shapes in the static MapBuilder Class                        
    
        foreach (var tile in hexMap.Tiles) //loops through all the tiles, assigns them a random value and instantiates and positions a gameObject for each of them.
        {
            GameObject instance = GameObject.Instantiate(tilePrefab);
            instance.transform.position = tile.CartesianPosition;
        }
    }
}
