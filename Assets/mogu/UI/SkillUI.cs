using System.Collections;
using System.Collections.Generic;
using TMPro;
using Tools.Runtime.Gameplay;
using Tools.Runtime.Gameplay.mogu;
using Tools.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

public class SkillUI : MonoBehaviour
{
    // Start is called before the first frame update

    public Image background;
    public TextMeshProUGUI NameText;
    public TextMeshProUGUI DesText;
    public TextMeshProUGUI Des2Text;
    public TextMeshProUGUI CostText;
    public GridIntMapUIRenderer gridRenderer;
    public void setdata(SkillBase skillBase)
    {
        NameText.text = skillBase.Name;
        var text =Replacer.Replace(skillBase.SkillSo.description,skillBase) ;
        CostText.text =skillBase.cost.ToString();
        if (skillBase.showMap)
        {
            DesText.text = text;
            DesText.gameObject.SetActive(true);
            Des2Text.gameObject.SetActive(false);
            if (gridRenderer != null )
            {
                gridRenderer.Render(skillBase.Map);
            }
        }
        else
        {
            gridRenderer.gameObject.SetActive(false);
            Des2Text.text = text;
            DesText.gameObject.SetActive(false);
            Des2Text.gameObject.SetActive(true);
        }
        // if (skillBase is AuraSkillBase skill)
        // {
        //     var ok = skill.IsActive;
        //     if (ok)
        //     {
        //         background.color = Color.green;
        //     }
        //     else
        //     {
        //         background.color = Color.red;
        //     }
        // }
    }

    public void setdata(SkillSO skillSO)
    {
        NameText.text = skillSO.Name;
        CostText.text = skillSO.cost.ToString();
        var text =Replacer.Replace(skillSO.description,skillSO);
        if (skillSO.showMap)
        {
                DesText.text = text;
                DesText.gameObject.SetActive(true);
                Des2Text.gameObject.SetActive(false);
            if (gridRenderer != null )
            {
                gridRenderer.Render(skillSO.Map);
            }
        }
        else
        {
            gridRenderer.gameObject.SetActive(false);
            Des2Text.text = text;
            DesText.gameObject.SetActive(false);
            Des2Text.gameObject.SetActive(true);
        }
    }
}
