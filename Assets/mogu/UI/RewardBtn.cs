using System;
using System.Collections;
using System.Collections.Generic;
using Tools.Core;
using Tools.Runtime.Gameplay;
using Tools.Runtime.Gameplay.Manager;
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class RewardBtn : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public string id;
    [Header("UI")]
    public Image Image;
    public Animator animator;
    public ChoosePanel choosePanel;
    //
    private DetailController _dc;
    private DetailController dc
    {
        get
        {
            if (_dc == null)
            {
                _dc = Services.Get<DetailController>();
            }
            return _dc;
        }
    }
    private void Start()
    {
        Image = GetComponent<Image>();
       
    }

    public void setdata(string id)
    {
        this.id = id;
        //根据id设置icon
        var so = Services.Get<UnitService>().GetMushroom(id);
        if (so != null)
        {
            if (so.icon!=null)
            {
                Image.sprite = so.icon;
            }
            
            if (so.animator!=null)
            {
                animator.runtimeAnimatorController = so.animator;
            }
        }
    }

    //点击后添加蘑菇入队
    public void OnClick()
    {
        Services.Get<RuntimeData>().AddMushroom(id);
        choosePanel.close1(this.transform);
        
        // 先放大，然后再旋转并缩小，完成后关闭面板
        Sequence seq = DOTween.Sequence();
        seq.Append(transform.DOScale(Vector3.one * 1.2f, 0.2f));
        seq.Append(transform.DOScale(Vector3.zero, 0.5f));
        seq.Join(transform.DORotate(new Vector3(0, 0, 360), 0.5f, RotateMode.FastBeyond360));
        seq.OnComplete(() =>
        {
            choosePanel.close();
        });
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        dc.ShowDetail(gameObject);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        dc.UnitdetailUI.SetActive(false);
    }

    private void OnDestroy()
    {
        dc.UnitdetailUI.SetActive(false);
    }
}
