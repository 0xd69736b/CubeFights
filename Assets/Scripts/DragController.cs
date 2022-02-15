using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Extensions;
using System;

public class DragController : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    public static Action<Vector2> onDragEvent, onBeginDragEvent, onEndDragEvent;
    

    public void OnDrag(PointerEventData eventData)
    {
        onDragEvent.SafeInvoke(eventData.delta);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        onBeginDragEvent.SafeInvoke(eventData.delta);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        onEndDragEvent.SafeInvoke(eventData.delta);
    }

}
