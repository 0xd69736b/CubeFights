using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Extensions;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        MainMenu,
        Game,
        Gameover
    }

    [SerializeField]
    private GameSettings gameSettings;
    [SerializeField]
    private Character char1, char2;
    [SerializeField]
    private GroundContainer groundContainer;
    [SerializeField]
    private CameraController cameraController;

    public Action<GameState> onGameStateChanged;
    public static GameManager Instance { get; private set; }

    private GameState currentState;
    private bool hasDeath;
    private Coroutine RoundRoutine;
    private bool roundRoutineStarted;
    private int playersCnt = 2;
    private GroundNavigation groundNavigation;
    private CellAddress[] cellAddresses;
    private Dictionary<int, Character> enemies;

    private string gameoverMsgTemplate = "The winner is {0} cube";
    private Dictionary<int, int> enemiesId = new Dictionary<int, int> { { 0, 1 }, { 1, 0 } };
    private Dictionary<Color, string> colorNames = new Dictionary<Color, string> { { Color.red, "Red" }, { Color.blue, "Blue" } };
    private int deadCharId = -1;

    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(this.gameObject);
        }

        Instance = this;
    }

    private void Start()
    {
        Init();
    }

    private void Init()
    {
        ChangeState(GameState.MainMenu);
        roundRoutineStarted = false;
        hasDeath = false;
        UIManager.Instance.SetOnGameOverPopupHideCallback(OnBackToMenu);
        groundContainer.Init(gameSettings.squareSize);
        groundNavigation = new GroundNavigation(groundContainer);
        char1.SetOnDeathCallback(OnCharDeath);
        char2.SetOnDeathCallback(OnCharDeath);
        char1.SetOnFinishedMoveCallback(OnCharacterMoved);
        char2.SetOnFinishedMoveCallback(OnCharacterMoved);
        char1.Init(gameSettings, groundNavigation);
        char2.Init(gameSettings, groundNavigation);
        cellAddresses = new CellAddress[] { new CellAddress { col = 0, row = 0 }, new CellAddress { col = 0, row = 0} };
        enemies = new Dictionary<int, Character> { { 0, char2 }, { 1, char1 } };
    }

    public Character GetEnemy(int charId)
    {
        return enemies[charId];
    }

    public void StartGame()
    {
        if(roundRoutineStarted)
        {
            return;
        }

        PrepareGame();
        ChangeState(GameState.Game);
        RoundRoutine = StartWaitForSecondCoroutine(gameSettings.roundLength, () => !hasDeath, Round, Endgame);
        roundRoutineStarted = true;
    }

    private void StartRoundRoutine()
    {
        if (roundRoutineStarted)
        {
            return;
        }
        RoundRoutine = StartWaitForSecondCoroutine(gameSettings.roundLength, () => !hasDeath, Round, Endgame);
        roundRoutineStarted = true;
    }

    private void StopRoundRoutine()
    {
        if (!roundRoutineStarted)
        {
            return;
        }

        StopWaitForSecondCoroutine(RoundRoutine);
        roundRoutineStarted = false;
    }



    private void PrepareGame()
    {
        hasDeath = false;
        deadCharId = -1;

        int rowsCount = UnityEngine.Random.Range(gameSettings.squareRowsRange.x, gameSettings.squareRowsRange.y);
        int colsCount = UnityEngine.Random.Range(gameSettings.squareColsRange.x, gameSettings.squareColsRange.y);

        int totalCols = colsCount * gameSettings.squareSize;
        int totalRows = rowsCount * gameSettings.squareSize;

        groundContainer.SetupGround(rowsCount, colsCount);
        groundNavigation.SetGroundDimensions(totalRows, totalCols);
        Spawner.GetSpawnCells(totalCols, totalRows, ref cellAddresses);

        int colorIdC1 = UnityEngine.Random.Range(0, playersCnt);
        int colorIdC2 = playersCnt - 1 - colorIdC1;

        enemies[colorIdC1] = char2;
        enemies[colorIdC2] = char1;

        groundNavigation.LocatePlayers(ref cellAddresses[0], colorIdC1, ref cellAddresses[1], colorIdC2);

        char1.SetupChar(colorIdC1, ref cellAddresses[0], ref cellAddresses[1]);
        char2.SetupChar(colorIdC2, ref cellAddresses[1], ref cellAddresses[0]);

        char1.ShowChar();
        char2.ShowChar();
    }

    private void Endgame()
    {
        StopWaitForSecondCoroutine(RoundRoutine);
        roundRoutineStarted = false;

        ChangeState(GameState.Gameover);
    }

    private void OnBackToMenu()
    {
        char1.HideChar();
        char2.HideChar();
        groundContainer.CleanGround();
        ChangeState(GameState.MainMenu);
    }

    private void OnCharDeath(int colorId)
    {
        if(hasDeath)
        {
            return;
        }

        hasDeath = true;
        string msg = string.Format(gameoverMsgTemplate, colorNames[gameSettings.charColors[enemiesId[colorId]]]);

        UIManager.Instance.SetGameoverPopupMsg(msg);
        Endgame();
    }


    private void ChangeState(GameState newState)
    {
        currentState = newState;

        onGameStateChanged.SafeInvoke(currentState);
    }


    private void Round()
    {
        char1.Action();

        if (hasDeath && deadCharId == char2.colorID)
        {
            return;
        }

        char2.Action();
    }


    private void OnCharacterMoved(int charId, CellAddress location)
    {
        enemies[charId].SetDestination(ref location);
    }

    private Coroutine StartWaitForSecondCoroutine(float waitDuration, Func<bool> condition, Action actionOnConditionSucces, Action actionOnConditionFail)
    {
        return StartCoroutine(WaitForSecondCoroutine(waitDuration, condition, actionOnConditionSucces, actionOnConditionFail));
    }

    private void StopWaitForSecondCoroutine(Coroutine coroutine)
    {
        if(coroutine != null)
        {
            StopCoroutine(coroutine);
        }
    }

    private IEnumerator WaitForSecondCoroutine(float waitDuration, Func<bool> condition, Action actionOnConditionSucces, Action actionOnConditionFail)
    {
        WaitForSeconds wfs = new WaitForSeconds(waitDuration);

        while(condition.SafeInvoke())
        {
            yield return wfs;
            actionOnConditionSucces.SafeInvoke();
        }
        actionOnConditionFail.SafeInvoke();
    }

}
