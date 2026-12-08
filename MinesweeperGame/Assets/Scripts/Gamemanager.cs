using UnityEngine;

public class Gamemanager : MonoBehaviour
{
    public static Gamemanager instance;
    int score = 0;
    int areaRevealed = 0;
    int areaRevealedGoal = 40;
    int radiusIncrease = 5;

    private void Awake()
    {
        if (instance == null) instance = this;
        else 
        {
            Debug.LogError("Multiple Gamemanager instances detected!");
            Destroy(gameObject);
        }
    }
    public void AddAreaRevealed(int amount)
    {
        areaRevealed += amount;
        if (areaRevealed >= areaRevealedGoal)
        {
            WorldMaker.instance.ChangeRadius(WorldMaker.instance.Radius + radiusIncrease);
            WorldMaker.instance.DeleteUnDiscovered();
            WorldMaker.instance.StartCoroutine(WorldMaker.instance.CreateArea());
            WorldMaker.instance.StartCoroutine(WorldMaker.instance.CreateArea(null, true));
            areaRevealedGoal = (int)Mathf.Round((WorldMaker.instance.Radius * WorldMaker.instance.Radius) / 1.3f);
        }
    }

}
