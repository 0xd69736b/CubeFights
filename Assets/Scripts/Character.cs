using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Extensions;

public class Character : MonoBehaviour
{
    private enum CharacterState
    {
        Idle,
        Movement,
        Attack,
        Death
    }

    [SerializeField]
    private GameObject charRoot;
    [SerializeField]
    private Rigidbody rb;
    [SerializeField]
    private Material mat;
    [SerializeField]
    private MeshRenderer meshRenderer;
    [SerializeField]
    private LayerMask enemyLayer;
    [SerializeField]
    private UIHPBar hpBar;

    private int Hp { get { return _hp; } set { _hp = value; onHPChanged.SafeInvoke(_hp, totalHp); } }
    private int totalHp;
    private int _hp;
    public int colorID { get; private set; }
    public CellAddress currentLocation;

    private Action<int> onDeath;
    private Action<int, int> onHPChanged;
    private Action<int, CellAddress> onFinishedMove;
    private Transform cachedTr;
    private CellAddress destination;
    private GameSettings gameSettings;
    private CharacterState currentState;
    private Character enemy;
    private GroundNavigation navigator;

    private RaycastHit[] raycasts;


    private void Awake()
    {
        cachedTr = transform;
    }

    public void Init(GameSettings settings, GroundNavigation navigator)
    {
        currentState = CharacterState.Idle;
        hpBar.SetCharacter(this);
        gameSettings = settings;
        this.navigator = navigator;
    }

    public void SetOnDeathCallback(Action<int> onDeathCallback)
    {
        onDeath = onDeathCallback;
    }

    public void SetOnHPChangedCallback(Action<int, int> onHpChangedCallback)
    {
        onHPChanged = onHpChangedCallback;
    }

    public void SetOnFinishedMoveCallback(Action<int, CellAddress> onFinishedMoveCallback)
    {
        onFinishedMove = onFinishedMoveCallback;
    }

    public void SetupChar(int colorId, ref CellAddress address, ref CellAddress destination)
    {
        colorID = colorId;
        currentLocation = address;
        this.destination = destination;
        SetPos(navigator.GetCellPosition(currentLocation.row, currentLocation.col));
        totalHp = UnityEngine.Random.Range(gameSettings.hp.x, gameSettings.hp.y);
        Hp = totalHp;
        mat.color = gameSettings.charColors[colorID];
        meshRenderer.material = mat;

        currentState = CharacterState.Movement;
        enemy = null;
    }


    public void SetDestination(ref CellAddress destination)
    {
        this.destination = destination;
    }

    private void SetPos(Vector3 pos)
    {
        rb.MovePosition(pos);
    }

    private void Attack()
    {
        int damage = UnityEngine.Random.Range(gameSettings.damage.x, gameSettings.damage.y);

        enemy.ReceiveDamage(damage);
    }

    public void ReceiveDamage(int damage)
    {
        Hp -= damage;

        if(_hp <= 0)
        {
            onDeath.SafeInvoke(colorID);
        }
    }

    public void Action()
    {
        //Debug.LogFormat("Current state: {0}", currentState);
        switch (currentState)
        {
            case CharacterState.Movement:
                Move();
                break;

            case CharacterState.Attack:
                Attack();
                break;

            default:
                break;
        }
    }

    private void Move()
    {
        if (CheckForEnemy())
        {
            Action();
            return;
        }

        Vector3 newPos = navigator.FindNextPosition(ref currentLocation, ref destination);
        SetPos(newPos);
        navigator.MovePlayer(ref currentLocation, colorID);

        onFinishedMove.SafeInvoke(colorID, currentLocation);
    }

    private bool CheckForEnemy()
    {
        CellAddress enemyAddress = new CellAddress { row = -1, col = -1 };
        if(navigator.CheckNeighborCellsForEnemy(ref currentLocation, ref enemyAddress))
        {
            enemy = GameManager.Instance.GetEnemy(colorID);
            ChangeState(CharacterState.Attack);
            return true;
        }

        return false;
    }

    private void ChangeState(CharacterState newState)
    {
        currentState = newState;
    }

    public void ShowChar()
    {
        charRoot.SetActive(true);
    }

    public void HideChar()
    {
        charRoot.SetActive(false);
    }

}
