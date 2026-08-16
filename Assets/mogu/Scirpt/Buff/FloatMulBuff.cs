using tools.runtime.gameplay.Buff;

namespace tools.runtime.gameplay.mogu.Scirpt.Buff
{
    public class FloatMulBuff:Buff<float>
    {
            
            private float buffvalue=0.5f; //
            public FloatMulBuff(string id,float value=0.5f,int order = 0) : base(id)
            {
                buffvalue = value;
                Order = order; // 设置较低的优先级，确保在 FloatBuff 之后结算
            }

            public override float Modify(float value)
            {
                return value*buffvalue;
            }
        
    }
}