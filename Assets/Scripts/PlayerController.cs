using UnityEngine;
using UnityEngine.InputSystem;
using static BoardManagerScript;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public BoardManagerScript boardManager;
    private Vector2Int currentCell;

    private bool currGameState;
    public void Spawn(BoardManagerScript bManager, Vector2Int cell)
    {
        boardManager = bManager;
        MoveTo(cell);
    }
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (!currGameState) 
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame)
            {
                GameManager.Instance.StartNewGame();
            }
            return;
        }
        Vector2Int nextCell;

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            nextCell = new Vector2Int(currentCell.x, currentCell.y + 1);
        }
        else if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            nextCell = new Vector2Int(currentCell.x, currentCell.y - 1);
        }
        else if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            nextCell = new Vector2Int(currentCell.x - 1, currentCell.y);
        }
        else if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            nextCell = new Vector2Int(currentCell.x + 1, currentCell.y);
        }
        else
        {
            return;
        }
        if(boardManager.isCellPassable(nextCell.x, nextCell.y))
        {
            GameManager.Instance.m_TurnManager.Tick();
            Cell cell = boardManager.GetCell(nextCell.x, nextCell.y);
            if (cell.ContainedObject != null)
            {
                bool characterMoved = cell.ContainedObject.PlayerWantsToEnter();
                if (characterMoved)
                {
                    MoveTo(nextCell);
                    cell.ContainedObject.PlayerEntered();
                }
                else 
                {
                    Debug.Log("Player cannot enter cell " + nextCell);
                }
            }
            else
            {
                MoveTo(nextCell);
            }
        }
    }

    private void MoveTo(Vector2Int cell)
    {
        
        currentCell = cell;
        transform.position = boardManager.CellToWorld(currentCell);
    }

    public void ChangeGameState(bool newGameState)
    {
        currGameState = newGameState;
    }
}
