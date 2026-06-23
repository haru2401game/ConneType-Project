using Unity.Jobs;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class RotThinkingMark : MonoBehaviour
{
    public float angle = 1;
    public float rotaSpeed = -250f;
    public bool rot = true;

    public void Update()
    {
        angle += rotaSpeed * Time.deltaTime;
        transform.rotation = Quaternion.Euler(0, 0, angle);
        if (angle <= -(360.0f * 2))
        {
            SceneManager.LoadScene("Result(Fail)");
        }
    }

}
