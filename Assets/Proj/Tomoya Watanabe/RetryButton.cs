using UnityEngine;
using UnityEngine.SceneManagement;

public class RetryButton : MonoBehaviour
{
    public void ChangePlayScene()
    {
        SceneManager.LoadScene("GameScene");
    }
}
