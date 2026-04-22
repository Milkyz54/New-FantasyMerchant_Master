using System;
using UnityEngine;

public enum GameFlowState
{
    Booting,
    MainMenu,
    Gameplay,
    Summary,
    FailState
}

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance { get; private set; }

    public GameFlowState CurrentState { get; private set; } = GameFlowState.Booting;
    public event Action<GameFlowState> OnStateChanged;

    private bool _bootCompleted;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        EnterMainMenu();
    }

    void Update()
    {
        if (!_bootCompleted)
        {
            _bootCompleted = SaveManager.Instance != null &&
                             GameSessionManager.Instance != null &&
                             Inventory.Instance != null &&
                             DailyCycleManager.Instance != null;
            if (!_bootCompleted)
                return;
        }

        if (CurrentState == GameFlowState.Gameplay && ShouldEnterFailState())
            SetState(GameFlowState.FailState);
    }

    public void EnterMainMenu() => SetState(GameFlowState.MainMenu);
    public void StartGameplay() => SetState(GameFlowState.Gameplay);
    public void OpenSummary() => SetState(GameFlowState.Summary);
    public void ReturnToGameplay() => SetState(GameFlowState.Gameplay);

    public void StartNewGame()
    {
        SaveManager.Instance?.DeleteSave();
        GameSessionManager.Instance?.InitializeSession();
        StartGameplay();
    }

    public bool ContinueGame()
    {
        bool loaded = SaveManager.Instance != null && SaveManager.Instance.HasSaveFile() && SaveManager.Instance.LoadGame();
        if (loaded)
            StartGameplay();
        return loaded;
    }

    bool ShouldEnterFailState()
    {
        if (Inventory.Instance == null || BankruptcyManager.Instance == null)
            return false;

        bool bankrupt = Inventory.Instance.gold <= 0 &&
                        BankruptcyManager.Instance.CurrentCrisisLevel == CrisisLevel.Critical &&
                        BankruptcyManager.Instance.HasActiveLoan &&
                        BankruptcyManager.Instance.DaysUntilLoanDue() == 0;
        return bankrupt;
    }

    void SetState(GameFlowState nextState)
    {
        if (CurrentState == nextState)
            return;

        CurrentState = nextState;
        OnStateChanged?.Invoke(nextState);
        Debug.Log($"[GameFlow] state -> {nextState}");
    }
}
