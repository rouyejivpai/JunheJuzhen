using System.Collections;
using System.Collections.Generic;
using Tools.Core;
using Tools.Runtime.Gameplay.Manager;
using UnityEngine;

public class ChoosePanel : MonoBehaviour
{
    public GameObject BtnPre;
        public void Init()
        {
            //获取一组蘑菇奖励
            var rewards = Services.Get<UnitService>().GetRewards();
            Debug.Log("获取到奖励"+rewards.Count);
                foreach (var reward in rewards)
                {
                    var btn = Instantiate(BtnPre, transform);
                    var rewardbtn = btn.GetComponent<RewardBtn>();
                    rewardbtn.setdata(reward);
                    rewardbtn.choosePanel = this;

                }
                gameObject.SetActive(true);
        }

        public void close1(Transform c) 
        {
            //清空子物体
            foreach (Transform child in transform)
            {
                child.gameObject.SetActive(child==c);
            }
        }
        public void close()
        {
            //清空子物体
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }
            //关闭界面
            gameObject.SetActive(false);
        }
}
