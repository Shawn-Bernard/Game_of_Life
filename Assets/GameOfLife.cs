using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;
using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class GameOfLife : MonoBehaviour
{
    [SerializeField] private Tilemap currentMap;
    [SerializeField] private Tilemap nextMap;

    [SerializeField] private Tile Alive;
    [SerializeField] private Tile Dead;

    [SerializeField] private PatternPicker pattern;

    [SerializeField] private float updateTime = 0.05f;

    public Dictionary<Vector3Int, bool> aliveCells;
    public Dictionary<Vector3Int, bool> cellsToCheck;

    private void Awake()
    {
        aliveCells = new Dictionary<Vector3Int, bool>();
        cellsToCheck = new Dictionary<Vector3Int, bool>();
    }
    void Start()
    {
        SetPattern(pattern);
    }

    private void SetPattern(PatternPicker pattern)
    {
        ClearMap();

        Vector3Int centerOffset = pattern.GetCenter();

        for (int i = 0; i < pattern.cells.Length; i++)
        {
            Vector3Int cell = pattern.cells[i] - centerOffset;
            currentMap.SetTile(cell, Alive);
            aliveCells.Add(cell, true);
        }

    }

    private void ClearMap() // Clearing my map 
    {
        currentMap.ClearAllTiles();
        nextMap.ClearAllTiles();
    }

    private void OnEnable()
    {
        StartCoroutine(Simulate());
    }

    private IEnumerator Simulate()
    {
        while (enabled)
        {
            UpdateMap();
            yield return new WaitForSeconds(updateTime);
        }
    }

    void UpdateMap()
    {
        // foreach vector 3 in the alive cells 
        foreach (var cell in aliveCells.Keys)
        {
            for (int x = -1; x <= 1 ; x++)
            {
                for (int y = -1; y <= 1; y++) 
                {
                    Vector3Int cellPosition = new Vector3Int (x, y);
                    // If the alive cell is true add it to cells
                    if (aliveCells[cell + cellPosition ])
                    cellsToCheck.Add(cell,aliveCells[cell]);
                    
                }
            }
        }

        foreach (var cell in cellsToCheck.Keys)
        {
            int neighbourCount = NeighborCount(cell);

            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    Vector3Int cellPosition = new Vector3Int(x, y);
                    // If the cell is false or neighbours count is equal to 3
                    // Setting my tile to alive & make the cell true
                    if (!cellsToCheck[cell + cellPosition] || neighbourCount == 3)
                    {
                        nextMap.SetTile(cell, Alive);
                        aliveCells.Add(cell,true);
                    }
                    // If my cell is true & neighbour count is less than 2 or count is greater than 3
                    else if (cellsToCheck[cell + cellPosition] && neighbourCount <= 2 || neighbourCount >= 3)
                    {
                        nextMap.SetTile(cell,Dead);
                        aliveCells.Remove(cell + cellPosition);
                    }
                    else
                    {
                        nextMap.SetTile(cell,currentMap.GetTile(cell + cellPosition));
                    }
                }
            } 
        }
        Tilemap oldMap = currentMap;
        currentMap = nextMap;
        nextMap = oldMap;
        nextMap.ClearAllTiles();

    }

    private int NeighborCount(Vector3Int cell)
    {
        int count = 0;

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0)
                {
                    Debug.Log("Vector 0,0 was found");
                    continue;
                }
                else if (aliveCells[cell])
                {
                    Debug.Log("Neighbour was counted");
                    count++;
                }
            }
        }
        return count;
    }

}
