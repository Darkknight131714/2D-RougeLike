using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WallObject : CellObject
{
    public Tile ObstacleTile;
    public int wallHealth;

    private Tile previousTile;
    public override void Init(Vector2Int cell)
    {
        base.Init(cell);
        previousTile = GameManager.Instance.BoardManager.GetCellTile(cell);
        GameManager.Instance.BoardManager.SetCellTile(cell, ObstacleTile);
    }

    public override void PlayerEntered()
    {
        GameManager.Instance.BoardManager.SetCellTile(m_Cell, previousTile);
        Destroy(gameObject);
    }

    public override bool PlayerWantsToEnter()
    {
        wallHealth = GameManager.Instance.PlayerAttacks(wallHealth);
        if (wallHealth > 0) 
        {
            return false;
        }
        Debug.Log("Wall destroyed");
        return true;
    }
}
