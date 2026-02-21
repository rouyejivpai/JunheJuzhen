using Tools.Core;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    //抽象意图配置类
    [CreateAssetMenu(fileName = "BehaviorConfig", menuName = "Behaviors/BehaviorConfig")]
    public abstract class BehaviorSO : ScriptableObject
    {
        public abstract BehaviorBase createBehavior();
    }

    //意图接口
    public abstract class BehaviorBase
    {

        public float targetTime = 2; //意图积攒目标时间

        //执行物体的控制器，时间间隔
        //返回是否继续执行意图
        public bool Execute(UnitController unit, float deltaTime)
        {
            //获取AI组件
            UnitAI ai = unit.ai;
            //检查意图条件
            if (!check(unit))
            {
                //如果意图条件不满足

                return false;
            }

            //积攒意图计时器
            ai.accruetime += deltaTime;
            if (ai.CurrentBehaviorBase != this)
            {
                ai.CurrentBehaviorBase = this;
                ai.accruetime = 0;
            }

            //如果计时器满了，执行
            if (ai.accruetime >= targetTime)
            {
                execute(unit);
                //重置积攒时间
                ai.accruetime = 0;
            }

            return true;
        }


        public virtual bool check(UnitController unit)
        {
            return false;
        }

        public virtual void execute(UnitController unit)
        {

        }

    }



}