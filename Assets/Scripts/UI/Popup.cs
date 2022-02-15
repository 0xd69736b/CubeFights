using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Extensions;

public class Popup : MonoBehaviour
{

    [SerializeField]
    private Text msg;
    [SerializeField]
    private GameObject root;

    private float showTime;

    private Coroutine showTimer;
    private System.Action onPopupHide;
    
    public void SetOnHideCallback(System.Action onHideCallback)
    {
        onPopupHide = onHideCallback;
    }

    public void SetMessage(string message)
    {
        msg.text = message;
    }

    public void Show(float showTime)
    {
        this.showTime = showTime;
        root.SetActive(true);
        StartTimer(showTime, Hide);
    }

    public void Show()
    {
        root.SetActive(true);
    }

    public void Hide()
    {
        root.SetActive(false);
        onPopupHide.SafeInvoke();
    }




    private Coroutine StartTimer(float time, System.Action onEndCallback)
    {
        return StartCoroutine(Timer(time, onEndCallback));
    }

    private void StopTimer()
    {
        if (showTimer != null)
        {
            StopCoroutine(showTimer);
            showTimer = null;
        }
    }

    private IEnumerator Timer(float time, System.Action onEndCallback)
    {
        while (time > 0)
        {
            yield return null;
            time -= Time.deltaTime;
        }

        onEndCallback.SafeInvoke();
    }

}
