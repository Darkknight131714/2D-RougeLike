using UnityEngine;
using UnityEngine.Tilemaps;

public class ExitObject : CellObject
{
    public Tile ExitTile;
    public override void Init(Vector2Int cell)
    {
        base.Init(cell);
        GameManager.Instance.BoardManager.SetCellTile(cell, ExitTile);
    }

    public override void PlayerEntered()
    {
        Debug.Log("Player reached the exit");
        Destroy(gameObject);
        GameManager.Instance.NewLevel();
    }

    public override bool PlayerWantsToEnter()
    {
        return true;
    }
}
