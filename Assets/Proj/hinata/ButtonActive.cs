using UnityEngine;
using UnityEngine.UI;

public class ButtonActive : MonoBehaviour
{
    public Button button1;
    public GameObject button2;
    private void Start()
    {
        bool isActive = false;
        button1.onClick.AddListener(() =>
        {
            isActive = !isActive;
            button2.SetActive(isActive);

        });
    }
}
