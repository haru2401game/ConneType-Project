using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class CountdownManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countdownText;
    [SerializeField] private Image backgroundImage;

    private void Start()
    {
        // 背景表示
        backgroundImage.gameObject.SetActive(true);

        if (StateManager.Instance.State == StateManager.GameState.Countdown)
        {
            StartCoroutine(CountdownCoroutine());
        }
    }

    private IEnumerator CountdownCoroutine()
    {
        countdownText.text = "3";
        yield return new WaitForSeconds(1f);

        countdownText.text = "2";
        yield return new WaitForSeconds(1f);

        countdownText.text = "1";
        yield return new WaitForSeconds(1f);

        countdownText.text = "START!";
        yield return new WaitForSeconds(1f);

        // カウントダウン終了
        countdownText.gameObject.SetActive(false);
        backgroundImage.gameObject.SetActive(false);

        StateManager.Instance.ChangeState(StateManager.GameState.Playing);
    }
}