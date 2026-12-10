using UnityEngine;
using UnityEngine.SceneManagement;

public class Load_Game : MonoBehaviour
{
    public void LoadGame()
    {
        SceneManager.LoadScene("Game_Scene");
    }
}
