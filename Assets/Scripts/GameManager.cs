using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public BoardManagerScript BoardManager;
    public PlayerController Player;
    public UIDocument gameUI;
    private Label FoodLabel;
    private Label LevelLabel;
    public TurnManager m_TurnManager { get; private set; }

    private int m_FoodAmount;
    private int m_initialFoodAmount = 10;
    private int m_attackDamage = 10;
    private int currLevel;
    private VisualElement m_GameOverPanel;
    private Label m_GameOverMessage;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        m_TurnManager = new TurnManager();
        m_TurnManager.OnTick += OnTurnHappen;
        FoodLabel = gameUI.rootVisualElement.Q<Label>("FoodLabel");
        LevelLabel = gameUI.rootVisualElement.Q<Label>("LevelLabel");
        m_GameOverPanel = gameUI.rootVisualElement.Q<VisualElement>("GameOverPanel");
        m_GameOverMessage = m_GameOverPanel.Q<Label>("GameOverMessage");
        StartNewGame();
    }

    public void StartNewGame()
    {
        currLevel = 0;
        m_GameOverPanel.style.visibility = Visibility.Hidden;
        NewLevel();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTurnHappen()
    {
        AddFood(-1);
    }

    public void AddFood(int amount)
    {
        m_FoodAmount += amount;
        FoodLabel.text = "Food : " + m_FoodAmount;
        if (m_FoodAmount <= 0)
        {
            Player.ChangeGameState(false);
            m_GameOverPanel.style.visibility = Visibility.Visible;
            m_GameOverMessage.text = "Game Over!\n\nYou traveled through " + currLevel + " levels\n Press Enter to Start New Game";

        }
    }

    public int PlayerAttacks(int otherHealth)
    {
        if(otherHealth < m_attackDamage)
        {
            return 0;

        }
        return otherHealth - m_attackDamage;
    }

    public void NewLevel()
    {
        BoardManager.ClearBoard();
        BoardManager.Init();
        Player.Spawn(BoardManager, new Vector2Int(1, 1));
        Player.ChangeGameState(true);
        currLevel++;
        m_FoodAmount = m_initialFoodAmount;
        FoodLabel.text = "Food : " + m_FoodAmount;
        LevelLabel.text = "Level : " + currLevel;
    }
}
