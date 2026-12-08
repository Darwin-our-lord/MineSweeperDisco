using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public void PlayGameButton()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }



}
