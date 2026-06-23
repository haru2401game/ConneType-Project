using UnityEngine;
using UnityEngine.SceneManagement;
public class TitleManager : MonoBehaviour 
{
    [SerializeField] private string sceneName = "GameScene";

    public void StartGame()
    {
        SceneManager.LoadScene(sceneName);
    }
}
