using UnityEngine;

public class StateManager : MonoBehaviour
{
    public static StateManager Instance { get; private set; }

    public enum GameState
    {
        Countdown,
        Playing,
        Paused,
        GameOver,
        GameClear
    }

    public GameState State { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        State = GameState.Countdown;
    }

    public void ChangeState(GameState newState)
    {
        State = newState;
    }
}