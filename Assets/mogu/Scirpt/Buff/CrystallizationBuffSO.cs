using System;
using Tools.Runtime.Gameplay;
using tools.runtime.gameplay.Buff;
using Unity.VisualScripting;

using UnityEngine;

namespace tools.runtime.gameplay.mogu.Scirpt.Buff
{
    [CreateAssetMenu(fileName = "CrystallizationBuff", menuName = "Gameplay/Buff/CrystallizationBuff")]
    public sealed class CrystallizationBuffSO : BuffSO
    {



        public override IRuntimeBuff CreateRuntime(object source = null)
        {
            var stats = RequireSource<UnitStats>(source);

            var buff = new CrystallizationBuff(
                id: GetRuntimeId(),
                order: Order);

            return BuildRuntime(buff, stats);
        }
    }



    public sealed class CrystallizationBuff : Buff<Null>
    {
        private readonly int _reduceAmount;
        private bool _consumed;

        public CrystallizationBuff(string id, int reduceAmount = 10, int order = 0) : base(id)
        {
            _reduceAmount = Mathf.Max(0, reduceAmount);
            Order = order;
        }

        public override Null Modify(Null onDamaged)
        {
            return null;
        }

        public override Buffable<Null> FindTarget(GameObject context)
        {
            var uc = context.GetComponent<UnitController>();
            var damegeable = uc.NullBuff ;
            return damegeable;
        }
    }
}


