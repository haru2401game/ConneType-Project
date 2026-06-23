using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ResultMessageManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI resultText;

    private StateManager.GameState previousState;

    private void Start()
    {
        resultText.gameObject.SetActive(false);
        previousState = StateManager.Instance.State;
    }

    private void Update()
    {
        var currentState = StateManager.Instance.State;

        if (currentState == previousState)
            return;

        previousState = currentState;

        switch (currentState)
        {
            case StateManager.GameState.GameOver:
                StartCoroutine(ShowResult("GAME OVER", "Thinking"));
                break;

            case StateManager.GameState.GameClear:
                StartCoroutine(ShowResult("COMPLETED!", "Result(Success)"));
                break;
        }
    }

    private IEnumerator ShowResult(string message, string sceneName)
    {
        resultText.text = message;
        resultText.gameObject.SetActive(true);

        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene(sceneName);
    }
}