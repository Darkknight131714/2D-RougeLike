using UnityEngine;

public class FoodObject : CellObject
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public int foodAmount;
    public override void PlayerEntered()
    {
        Destroy(gameObject);
        GameManager.Instance.AddFood(foodAmount);
    }

    public override bool PlayerWantsToEnter()
    {
        return true;
    }
}
