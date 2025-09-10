using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Cell : MonoBehaviour
{

    public GameObject cube;

    //public Grid grid;

    private Tilemap tilemap;

    public Dictionary<Vector2Int, bool> DiGrid = new Dictionary<Vector2Int, bool>();


    public int[,] Neighbours;

    public int X;
    public int Y;
    //private RaycastHit hit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tilemap = GetComponent<Tilemap>();

        
        for (int y = 0; y < Y; y++)
        {
            for (int x = 0; x < X; x++)
            {
                DiGrid.Add(new Vector2Int(x, y),true);
                Instantiate(cube, new Vector2(x,y),Quaternion.identity);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        

        if (Input.GetMouseButtonDown(0))//Getting the left click of the mouse
        {
            //When it is clicked getting the position
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                Instantiate(cube, hit.point, Quaternion.identity);
            }
            
        }
    }

    public void NeighBourCheck()
    {

    }
}
