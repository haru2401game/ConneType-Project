using System.Collections;
using TMPro;
using UnityEngine;

public class BackgroundTextManager : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private TextMeshProUGUI textPrefab;

    [Header("Parent")]
    [SerializeField] private RectTransform parentRect;

    [Header("Spawn")]
    [SerializeField] private float spawnInterval = 1.0f;

    [Header("Speed")]
    [SerializeField] private float minSpeed = 200.0f;
    [SerializeField] private float maxSpeed = 400.0f;

    [Header("Position")]
    [SerializeField] private float spawnX = 1100.0f;
    [SerializeField] private float destroyX = -1100.0f;
    [SerializeField] private float minY = -400.0f;
    [SerializeField] private float maxY = 400.0f;

    private int previousIndex = -1;

    private readonly string[] words =
    {
        "CONNECT",
        "NETWORK",
        "LINK",
        "HTTP",
        "HTTPS",
        "WWW",
        "TCP/IP",
        "DNS",
        "SERVER",
        "CLIENT",
        "ROUTER",
        "GOOGLE",
        "YOUTUBE",
        "GITHUB",
        "CHATGPT",
        "NOTE",
        "KEYBOARD",
        "TYPE",
        "INPUT",
        "KEY",
        "KEYBOARD",
        "TYPE",
        "TYPING",
        "INPUT",
        "OUTPUT",
        "ENTER",
        "SHIFT",
        "SPACE",
        "DELETE",
        "BACKSPACE",
        "DEBUG",
        "COMPILE",
        "VARIABLE",
        "FUNCTION",
        "CLASS",
        "OBJECT",
        "VECTOR",
        "STRING",
        "ARRAY",
        "POINTER",
        "C#",
        "UNITY",
        "GOOGLE",
        "YOUTUBE",
        "GITHUB",
        "CHATGPT",
        "NOTE",
        "WIKIPEDIA",
        "AMAZON",
        "X",
        "STEAM",
        "CONNECT",
        "CONNECTED",
        "CONNECTION",
        "LINK",
        "JOIN",
        "SIGNAL",
        "ONLINE",
        "OFFLINE",
        "ACCESS",
        "UPLOAD",
        "DOWNLOAD",
        "SYNC",
        "ABC123",
        "ASDFGH",
        "QWERTY",
        "ZXCVBN",
        "NULL",
        "ERROR",
        "404",
        "127.0.0.1",
        "192.168.1.1",
        "255.255.255.0",
        "https://",
        "www.",
        ".com",
        ".net",
        ".jp"
    };

    private void Start()
    {
        StartCoroutine(SpawnCoroutine());
    }

    private IEnumerator SpawnCoroutine()
    {
        while (true)
        {
            SpawnText();

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnText()
    {
        TextMeshProUGUI text = Instantiate(textPrefab, parentRect);

        int index;

        do
        {
            index = Random.Range(0, words.Length);
        }
        while (index == previousIndex);

        previousIndex = index;

        text.text = words[index];

        RectTransform rect = text.GetComponent<RectTransform>();

        rect.anchoredPosition = new Vector2(
            spawnX,
            Random.Range(minY, maxY));

        float speed = Random.Range(minSpeed, maxSpeed);

        StartCoroutine(MoveText(rect, speed));
    }

    private IEnumerator MoveText(RectTransform rect, float speed)
    {
        while (rect.anchoredPosition.x > destroyX)
        {
            rect.anchoredPosition += Vector2.left * speed * Time.deltaTime;

            yield return null;
        }

        Destroy(rect.gameObject);
    }
}