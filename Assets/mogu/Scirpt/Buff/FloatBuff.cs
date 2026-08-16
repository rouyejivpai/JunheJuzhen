using tools.runtime.gameplay.Buff;
namespace tools.runtime.gameplay.mogu.Scirpt.Buff
{
    public class FloatBuff:Buff<float>
    {
        private float buffvalue=15; // 这个 Buff 增加 15 点产出，可以根据需要调整
        public FloatBuff(string id,float value=5,int order = 0) : base(id)
        {
            buffvalue = value;
                Order = order;
                if (buffvalue<0)
                {
                    Order = 2;
                }
        }

        public override float Modify(float value)
        {
            return value+buffvalue;
        }
    }
}