using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BoardManagerScript : MonoBehaviour
{

    public class Cell
    {
        public bool isPassable;
        public CellObject ContainedObject;
    };

    public int width;
    public int height;
    public Tile[] groundTiles;
    public Tile[] wallTiles;
    private Cell[,] boardCells;
    private Grid m_Grid;

    private Tilemap tilemap;
    public PlayerController Player;
    public List<CellObject> foodPrefabs;
    private List<Vector2Int> emptyCells;
    public List<WallObject> wallPrefabs;
    public ExitObject exitObject;

    public Vector2Int foodRange;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Init()
    {
        emptyCells = new List<Vector2Int>();
        m_Grid = GetComponentInChildren<Grid>();
        tilemap = GetComponentInChildren<Tilemap>();
        boardCells = new Cell[width, height];
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                boardCells[i, j] = new Cell();
                if (i== 0 || j== 0 || i == width - 1 || j == height - 1)
                {
                    boardCells[i, j].isPassable = false;
                    tilemap.SetTile(new Vector3Int(i, j, 0), wallTiles[Random.Range(0, wallTiles.Length)]);

                }
                else
                {
                    boardCells[i, j].isPassable = true;
                    tilemap.SetTile(new Vector3Int(i, j, 0), groundTiles[Random.Range(0, groundTiles.Length)]);
                    emptyCells.Add(new Vector2Int(i, j));
                }
            }
        }
        emptyCells.Remove(new Vector2Int(1, 1));
        ExitObject exit = (ExitObject)Instantiate(exitObject);
        Vector2Int exitCell = new Vector2Int(width-2, height-2);
        AddObject(exit, exitCell);
        emptyCells.Remove(exitCell);
        GenerateFood();
        GenerateWall();
    }

    public Vector3 CellToWorld(Vector2Int cellIndex)
    {
        return m_Grid.GetCellCenterWorld((Vector3Int)cellIndex);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool isCellPassable(int  i,int j)
    {
        if(i < 0 || j < 0 || i >= width || j >= height)
        {
            return false;
        }
        return boardCells[i, j].isPassable;
    }

    public Cell GetCell(int i, int j)
    {
        if (i < 0 || j < 0 || i >= width || j >= height)
        {
            return null;
        }
        return boardCells[i, j];
    }

    void GenerateFood()
    {
        int foodCount = Random.Range(foodRange.x, foodRange.y + 1);
        for (int i = 0; i < foodCount; ++i)
        {
            if(emptyCells.Count == 0)
            {
                Debug.LogWarning("No empty cells available to generate food.");
                return;
            }
            int randomIdx = Random.Range(0, emptyCells.Count);
            Vector2Int randomCell = emptyCells[randomIdx];
            int randomFoodIdx = Random.Range(0, foodPrefabs.Count);
            FoodObject newFood = (FoodObject)Instantiate(foodPrefabs[randomFoodIdx]);
            AddObject(newFood, randomCell);
            emptyCells.RemoveAt(randomIdx);
        }
    }

    void GenerateWall()
    {
        int wallCount = Random.Range(6, 10);
        for (int i = 0; i < wallCount; ++i)
        {
            if (emptyCells.Count == 0)
            {
                Debug.LogWarning("No empty cells available to generate wall.");
                return;
            }
            int randomIdx = Random.Range(0, emptyCells.Count);
            Vector2Int randomCell = emptyCells[randomIdx];
            int randomWallIdx = Random.Range(0, wallPrefabs.Count);
            WallObject newWall = Instantiate(wallPrefabs[randomWallIdx]);
            AddObject(newWall,randomCell);
            emptyCells.RemoveAt(randomIdx);
        }
    }

    public void SetCellTile(Vector2Int cellIndex, Tile tile)
    {
        tilemap.SetTile(new Vector3Int(cellIndex.x, cellIndex.y, 0), tile);
    }

    public Tile GetCellTile(Vector2Int cellIndex) 
    { 
        return (Tile)tilemap.GetTile(new Vector3Int(cellIndex.x, cellIndex.y, 0));
    }

    void AddObject(CellObject obj, Vector2Int coord)
    {
        Cell data = boardCells[coord.x, coord.y];
        obj.transform.position = CellToWorld(coord);
        data.ContainedObject = obj;
        obj.Init(coord);
    }

    public void ClearBoard()
    {
        if (boardCells == null) 
        {  
            return; 
        }
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                Cell cell = boardCells[i, j];
                if(cell.ContainedObject != null)
                {
                    Destroy(cell.ContainedObject.gameObject);
                    cell.ContainedObject = null;
                }
                tilemap.SetTile(new Vector3Int(i, j, 0), null);
            }
        }
        Debug.Log("Board cleared");
    }
}
