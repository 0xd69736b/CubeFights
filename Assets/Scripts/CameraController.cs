using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    private Vector3 offsetFromLookPoint;
    [SerializeField]
    private Camera cam;
    [SerializeField]
    private float rotationSpeed;

    [SerializeField]
    private Transform target1, target2;
    [SerializeField]
    private float smoothTime;
    [SerializeField]
    private float deltaShiftCoef;

    private Transform cachedTr;
    private Quaternion initialRot;
    private Vector3 initialPos;
    private Vector3 lookPoint;
    private bool canTrack;
    private float halfCamFov;
    private Vector3 currentVelocity;
    private bool notCalculatedPos = false;
    private int framesToSkip = 7;
    private int framesSkipped;

    private void Awake()
    {
        cachedTr = transform;
        initialRot = cachedTr.rotation;
        initialPos = cachedTr.position;
        halfCamFov = cam.fieldOfView * 0.5f;

        DragController.onDragEvent +=OnDrag;
    }

    private void Start()
    {
        GameManager.Instance.onGameStateChanged += OnGameStateChanged;
        
    }

    private void ResetCamera()
    {
        cachedTr.rotation = initialRot;
        cachedTr.position = initialPos;
        gotNewPos = false;
        movingCloser = false;
    }

    private void OnGameStateChanged(GameManager.GameState currentState)
    {

        switch(currentState)
        {
            case GameManager.GameState.Game:
                canTrack = true;
                framesSkipped = 0;
                notCalculatedPos = true;
                break;

            case GameManager.GameState.Gameover:
            case GameManager.GameState.MainMenu:
                ResetCamera();
                canTrack = false;
                break;

            default:
                break;
        }
    }

    public void OnDrag(Vector2 delta)
    {
        if(movingCloser)
        {
            return;
        }

        RotateOn(rotationSpeed * delta.x * Time.deltaTime);
    }

    public void RotateOn(float degrees)
    {   
        cachedTr.RotateAround(lookPoint, Vector3.up, degrees);
    }

    private void LateUpdate()
    {
        if (canTrack && notCalculatedPos)
        {
            ++framesSkipped;
            if (framesSkipped == framesToSkip)
            {
                CalcCamPos();
                notCalculatedPos = false;
            }
        }
        else if(canTrack && !notCalculatedPos)
        {
            MoveCamCloser();
        }
    }

    Vector3 endpoint;
    float distOnStart;
    float initialDist;

    private void CalcCamPos()
    {
        distOnStart = (target2.position - target1.position).magnitude;
        initialDist = distOnStart;
        lookPoint = Vector3.MoveTowards(target1.position, target2.position, distOnStart * 0.5f);

        float halfdist = distOnStart * 0.5f;
        float angleAlpha = 90 - halfCamFov;
        float distFromLookPointToCam = halfdist * Mathf.Tan(Mathf.Deg2Rad * angleAlpha);

        Vector2 v2 = new Vector2(lookPoint.x, lookPoint.z);
        Vector2 v2P = Vector2.Perpendicular(v2);
        Vector3 v3 = new Vector3(v2P.x, 0, -v2P.y);

        endpoint = v3.normalized * distFromLookPointToCam + offsetFromLookPoint;

        cachedTr.position = endpoint;
        cachedTr.LookAt(lookPoint);
    }

    private bool movingCloser = false;
    private bool gotNewPos = false;
    Vector3 endPos;

    [SerializeField]
    float threshDist = 1;
    [SerializeField]
    float threshSqrMagnitude = 0.1f;
    [SerializeField]
    float threshDelta = 1.5f;
    [SerializeField]
    AnimationCurve shiftCoefCurve;

    private void MoveCamCloser()
    {
        if (!movingCloser)
        {
            float dist = (target2.position - target1.position).magnitude;
            float delta = distOnStart - dist;

            if(delta < threshDelta || dist < threshDist)
            {
                return;
            }

            distOnStart = dist;

            gotNewPos = true;
            movingCloser = true;

            float shiftCoefKey = distOnStart / initialDist;

            endPos = Vector3.MoveTowards(cachedTr.position, lookPoint, delta * shiftCoefCurve.Evaluate(shiftCoefKey));
        }
        if (gotNewPos)
        {
            movingCloser = true;
            cachedTr.position = Vector3.SmoothDamp(cachedTr.position, endPos, ref currentVelocity, smoothTime);// Vector3.Lerp(cachedTr.position, endPos, Time.deltaTime);
            cachedTr.LookAt(lookPoint);
        }

        if((cachedTr.position - endPos).sqrMagnitude < threshSqrMagnitude)
        {
            gotNewPos = false;
            movingCloser = false;
        }
    }

    private void OnDrawGizmos()
    {
        DrawCubeInPoint(lookPoint, Color.yellow, 1);
        DrawCubeInPoint(endpoint, Color.green, 2);
        DrawCubeInPoint(endPos, Color.cyan, 1);
        
    }


    private void DrawCubeInPoint(Vector3 point, Color color, int cubeSize)
    {
        Gizmos.color = color;
        Gizmos.DrawWireCube(point, Vector3.one * cubeSize);
        Gizmos.DrawWireSphere(point, cubeSize * 0.1f);
    }


}
