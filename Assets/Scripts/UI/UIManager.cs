using UnityEngine;


public class UIManager: MonoBehaviour
{
    [SerializeField]
    private Popup gameoverPopup;
    [SerializeField]
    private MainMenuScreen menuScreen;
    [SerializeField]
    private GameSettings gameSettings;

    public static UIManager Instance { get; private set; }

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
        GameManager.Instance.onGameStateChanged += OnGameStateChanged;
    }

    private void OnGameStateChanged(GameManager.GameState newState)
    {
        switch (newState)
        {
            case GameManager.GameState.MainMenu:
                menuScreen.Show();
                break;

            case GameManager.GameState.Game:
                menuScreen.Hide();
                break;

            case GameManager.GameState.Gameover:
                gameoverPopup.Show(gameSettings.gameoverMsgShowLength);
                break;

            default:
                break;
        }
    }

    public void SetOnGameOverPopupHideCallback(System.Action onHideCallback)
    {
        gameoverPopup.SetOnHideCallback(onHideCallback);
    }

    public void SetGameoverPopupMsg(string msg)
    {
        gameoverPopup.SetMessage(msg);
    }

}

