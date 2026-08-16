using tools.runtime.gameplay.Buff;
namespace tools.runtime.gameplay.mogu.Scirpt.Buff
{
    public class GridoutputBuff:Buff<float>
    {
        private float buffvalue=15; // 这个 Buff 增加 15 点产出，可以根据需要调整
        public GridoutputBuff(string id) : base(id)
        {
            
        }

        public override float Modify(float value)
        {
            return value+buffvalue;
        }
    }
}