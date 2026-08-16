using System;
using Tools.Core;
using Tools.Runtime.Gameplay;
using tools.runtime.gameplay.Buff;
using Tools.Runtime.Gameplay.Manager;

using UnityEngine;

namespace tools.runtime.gameplay.mogu.Scirpt.Buff
{
    [CreateAssetMenu(fileName = "SpreadBuff", menuName = "Gameplay/Buff/SpreadBuff")]
    public sealed class SpreadBuffSO : BuffSO
    {
        


        public override IRuntimeBuff CreateRuntime(object source = null)
        {
            var stats = RequireSource<UnitStats>(source);

            var buff = new SpreadBuff(
                id: GetRuntimeId(),
                
                order: Order);

            return BuildRuntime(buff, stats);
        }
    }



    public sealed class SpreadBuff : Buff<Action<UnitStats>>
    {
  

        public SpreadBuff(string id, int order = 0) : base(id)
        {

            Order = order;
        }

        public override Action<UnitStats> Modify(Action<UnitStats> ondie)
        {
            return state =>
            {
                
                ondie?.Invoke(state);
                if (!state.controller.CurrentGrid.isfull)
                {
                    var pos = state.controller.Pos;
                    Services.Get<UnitService>().CreateUnit("E006", pos);
                }
                
            };
        }

        public override Buffable<Action<UnitStats>> FindTarget(GameObject context)
        {
            var uc = context.GetComponent<UnitController>();
            var damegeable = uc.OnDeathWord;
            return damegeable;
        }
    }
}