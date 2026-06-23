using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BackTitle : MonoBehaviour
{
    public void ChangeScene()
    {
        SceneManager.LoadScene("Titlescene");
    }
}
