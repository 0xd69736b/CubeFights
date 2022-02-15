using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIHPBar : MonoBehaviour
{
    [SerializeField]
    private Text HpText;
    [SerializeField]
    private Image HpImage;
    [SerializeField]
    private GameObject root;

    private Character target;

    public void Show()
    {
        root.SetActive(true);
    }

    public void Hide()
    {
        root.SetActive(false);
    }

    public void SetCharacter(Character target)
    {
        this.target = target;
        target.SetOnHPChangedCallback(OnHpChanged);
    }

    private void OnHpChanged(int current, int total)
    {
        HpImage.fillAmount = current / (float)total;
        HpText.text = string.Format("{0}/{1}", current, total);
    }

}
