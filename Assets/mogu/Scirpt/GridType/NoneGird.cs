using tools.runtime.gameplay.mogu.Scirpt.Buff;
using Unity.VisualScripting;
using UnityEngine;

namespace Tools.Runtime.Gameplay
{
    [CreateAssetMenu(fileName = "NoneGirdSO", menuName = "GridType/NoneGirdSO")]
    public class NoneGird:GridTypeSO
    {
        public override string Name => "空";
        public override void OnEnter(GridCell grid)
        {
            base.OnEnter(grid);
            grid.isAir = true;
        }

        public override void OnExit(GridCell grid)
        {
            base.OnExit(grid);
            grid.isAir = false;
        }
    }
}