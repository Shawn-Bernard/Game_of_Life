using UnityEngine;

[CreateAssetMenu(menuName = "GameOfLife")]

public class PatternPicker : ScriptableObject
{
    [SerializeField] public Vector3Int[] cells;
    /// <summary>
    /// Gets the center of the map  
    /// </summary>
    /// <returns></returns>
    public Vector3Int GetCenter()
    {
        // Checking to see if my cell is first 
        if (cells == null || cells.Length == 0)
        {
            return Vector3Int.zero;
        }
        
        Vector3Int min = Vector3Int.zero;
        Vector3Int max = Vector3Int.zero;

        for (int i = 0; i < cells.Length; i++)
        {
            Vector3Int cell = cells[i];
            // Getting the min & max of cell position
            min.x = Mathf.Min(cell.x, min.x);
            min.y = Mathf.Min(cell.y, min.y);
            max.x = Mathf.Max(cell.x, max.x);
            max.y = Mathf.Max(cell.y, max.y);
        }

        return (min + max) / 2 ;
    }
}
