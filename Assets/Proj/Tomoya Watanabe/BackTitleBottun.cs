using UnityEngine;
using UnityEngine.SceneManagement;

public class BackTitleBottun : MonoBehaviour
{
    public void ChangeTitleScene()
    {
        SceneManager.LoadScene("Titlescene");
    }
}
