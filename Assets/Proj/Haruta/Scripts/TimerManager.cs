using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimerManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Image timerScreenColor;
    [SerializeField] private GameObject timerScreenImage;

    [SerializeField] private Image timerBar;

    private float maxTime = 40.0f;

    private float remainingTime = 0.0f;

    private void Start()
    {
        remainingTime = maxTime;
        UpdateTimerText();
    }

    private void Update()
    {
        if (StateManager.Instance.State != StateManager.GameState.Playing)
        {
            return;
        }

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0)
        {
            remainingTime = 0;
            StateManager.Instance.ChangeState(StateManager.GameState.GameOver);
        }

        UpdateTimerText();
        UpdateTimerColor();
        UpdateTimeBar();
    }

    private void UpdateTimerText()
    {
        int seconds = Mathf.FloorToInt(remainingTime);
        int centiseconds = Mathf.FloorToInt((remainingTime - seconds) * 100);

        timerText.text = $"{seconds:00}:{centiseconds:00}";
    }

    private void UpdateTimerColor()
    {
        // 5秒以下で赤点滅
        if (remainingTime <= 5.0f)
        {
            timerScreenImage.SetActive(true);

            bool isRed = Mathf.FloorToInt(Time.time * 4) % 2 == 0;

            timerText.color = isRed ? Color.red : Color.white;

            // 半透明の赤を点滅させる
            timerScreenColor.color = isRed
                ? new Color(1f, 0f, 0f, 0.15f)
                : new Color(1f, 0f, 0f, 0f);
        }
        // 10秒以下で黄色
        else if (remainingTime <= 10.0f)
        {
            timerScreenImage.SetActive(false);

            timerText.color = Color.yellow;
        }
        else
        {
            timerScreenImage.SetActive(false);

            timerText.color = Color.white;
        }
    }

    private void UpdateTimeBar()
    {
        timerBar.fillAmount = remainingTime / maxTime;

        if (remainingTime <= 5.0f)
        {
            timerBar.color = Color.red;
        }
        else if (remainingTime <= 10.0f)
        {
            timerBar.color = Color.yellow;
        }
        else
        {
            timerBar.color = Color.green;
        }
    }
}