using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TypingManager : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private TextMeshProUGUI completedText;
    [SerializeField] private TextMeshProUGUI currentText;
    [SerializeField] private TextMeshProUGUI nextText;

    [Header("Answer")]
    [SerializeField] private string answerWord = "https://haru2401game.github.io/ConneType/";
    [Header("SE")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip successSE;
    [SerializeField] private AudioClip missSE;

    [Header("Animation")]
    [SerializeField] private float pulseSpeed = 3.0f;
    [SerializeField] private float pulseScale = 0.15f;

    [Header("Progress")]
    [SerializeField] private TextMeshProUGUI progressText;

    [Header("Effect")]
    [SerializeField] private Image missFlashImage;

    [SerializeField] private float flashSpeed = 10.0f;
    private float flashAlpha = 0.0f;

    private RectTransform currentRect;
    private Vector3 defaultScale;

    private char[] answerChars;
    private int currentIndex;

    private void Start()
    {
        answerWord = answerWord.ToLower();
        answerChars = answerWord.ToCharArray();

        ShuffleAnswer();

        currentIndex = 0;

        currentRect = currentText.GetComponent<RectTransform>();
        defaultScale = currentRect.localScale;

        UpdateDisplay();
    }

    private void Update()
    {
        PulseCurrentText();

        UpdateMissFlash();

        if (StateManager.Instance.State != StateManager.GameState.Playing)
            return;

        if (currentIndex >= answerChars.Length)
            return;

        if (Input.inputString.Length > 0)
        {
            char inputChar = char.ToLower(Input.inputString[0]);

            if (inputChar == answerChars[currentIndex])
            {
                audioSource.PlayOneShot(successSE);

                currentIndex++;
                UpdateDisplay();

                if (currentIndex >= answerChars.Length)
                {
                    progressText.text =
                        "CONNECTION\nESTABLISHED";

                    StateManager.Instance.ChangeState(StateManager.GameState.GameClear);
                }
            }
            else
            {
                audioSource.PlayOneShot(missSE);

                flashAlpha = 0.3f;

                Color color = missFlashImage.color;
                color.a = flashAlpha;
                missFlashImage.color = color;
            }
        }
    }

    private void UpdateDisplay()
    {
        completedText.text =
            currentIndex > 0
            ? answerChars[currentIndex - 1].ToString()
            : "";

        currentText.text =
            currentIndex < answerChars.Length
            ? answerChars[currentIndex].ToString()
            : "";

        nextText.text =
            currentIndex + 1 < answerChars.Length
            ? answerChars[currentIndex + 1].ToString()
            : "";

        int percent = Mathf.RoundToInt(
            (float)currentIndex / answerChars.Length * 100f);

        progressText.text =
            $"CONNECTING...\n{percent}%";
    }

    private void ShuffleAnswer()
    {
        for (int i = 0; i < answerChars.Length; i++)
        {
            int randomIndex = Random.Range(i, answerChars.Length);

            char temp = answerChars[i];
            answerChars[i] = answerChars[randomIndex];
            answerChars[randomIndex] = temp;
        }
    }

    private void PulseCurrentText()
    {
        float scale = 1.0f + Mathf.Sin(Time.time * pulseSpeed) * pulseScale;

        currentRect.localScale = defaultScale * scale;
    }

    private void UpdateMissFlash()
    {
        if (flashAlpha > 0)
        {
            flashAlpha -= Time.deltaTime * flashSpeed;

            Color color = missFlashImage.color;
            color.a = flashAlpha;
            missFlashImage.color = color;
        }
    }
}