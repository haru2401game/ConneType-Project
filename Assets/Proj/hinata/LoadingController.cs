using UnityEngine;

public class LoadingController : MonoBehaviour
{
    [SerializeField] private GameObject loading;
    [SerializeField] private GameObject loadingBGImage;
    [SerializeField] private GameObject startButton;
    [SerializeField] private GameObject endButton;
    [SerializeField] private GameObject startText;

    [SerializeField] private float loadingTime = 1.0f;

    private float timer;

    void Start()
    {
        loading.SetActive(true);
        loadingBGImage.SetActive(true);
        startButton.SetActive(false);
        endButton.SetActive(false);
        startText.SetActive(false);
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= loadingTime)
        {
            loading.SetActive(false);
            loadingBGImage.SetActive(false);

            startButton.SetActive(true);
            startText.SetActive(true);

            enabled = false; // Update停止
        }
    }
}