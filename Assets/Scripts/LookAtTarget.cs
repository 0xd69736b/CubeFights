using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtTarget : MonoBehaviour
{

    [SerializeField]
    private Transform target;

    private Transform cachedTr;
    private void Awake()
    {
        cachedTr = transform;
    }

    private void LateUpdate()
    {
        Look();
    }

    private void Look()
    {
        Vector3 endPoint = cachedTr.position + cachedTr.position - target.position;

        cachedTr.LookAt(endPoint, Vector3.up);
    }


}
