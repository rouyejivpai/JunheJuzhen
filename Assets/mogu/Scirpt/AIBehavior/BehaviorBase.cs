using Tools.Core;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    //抽象意图配置类
    [CreateAssetMenu(fileName = "BehaviorConfig", menuName = "Behaviors/BehaviorConfig")]
    public abstract class BehaviorSO : ScriptableObject
    {
        public float targetTime = 2; //意图积攒目标时间
        public abstract BehaviorBase createBehavior();
    }

    //意图接口
    public abstract class BehaviorBase
    {
        public BehaviorSO so;
        public float targetTime; //意图积攒目标时间
        public SkillContext skillContext = new SkillContext(null);

        public BehaviorBase(BehaviorSO So)
        {
            so = So;
                targetTime = So.targetTime;
        }

        //检查意图条件，并设置好技能上下文
        public virtual bool check(UnitController unit)
        {
            skillContext.Owner = unit.combat;
            return false;
        }

        public virtual void execute(UnitController unit)
        {
            
        }

    }



}