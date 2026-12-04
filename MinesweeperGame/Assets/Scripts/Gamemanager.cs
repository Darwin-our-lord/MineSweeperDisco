using UnityEngine;

public class Gamemanager : MonoBehaviour
{
    public static Gamemanager instance;
    int score = 0;
    int areaRevealed = 0;
    int areaRevealedGoal = 40;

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
            WorldMaker.instance.StartCoroutine(WorldMaker.instance.CreateArea());
            areaRevealedGoal += 40;
            WorldMaker.instance.ChangeRadius(areaRevealedGoal/10);
        }
    }

}
