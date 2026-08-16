using tools.runtime.gameplay.mogu.Scirpt.Buff;
using Unity.VisualScripting;
using UnityEngine;

namespace Tools.Runtime.Gameplay
{
    [CreateAssetMenu(fileName = "SwampSO", menuName = "GridType/SwampSO")]
    public class swamp:GridTypeSO
    {
        public override string Name => "沼泽";
        public override void OnEnter(GridCell grid)
        {
            base.OnEnter(grid);
            //增加buff
            grid.BuffManager.Add(grid.output, new FloatMulBuff("swamp", 0.5f,1),this);
        }

        public override void OnExit(GridCell grid)
        {
            base.OnExit(grid);
            //移除buff
            grid.BuffManager.Remove("swamp");
        }
    }
}