
using System;
using tools.runtime.gameplay.Buff;
using UnityEngine;

namespace tools.runtime.gameplay.mogu.Scirpt.Buff
{
    //条件buff
    public class FloatIFBuff:Buff<float>
    {
        private float _buffValue=15; // 这个 Buff 增加 15 点产出，可以根据需要调整
        private Action<bool> _callback;//条件回调
        
        private bool? _lastResult; // null 表示从未通知过
        public FloatIFBuff(string id,float value=5,int order = 0,Action<bool> callback =null) : base(id)
        {
            _buffValue = value;
            Order = order;
            

            this._callback = callback;
            
        }

        public void SetCallback(Action<bool> callback)
        {
            _callback = callback;
        }
        public override float Modify(float value)
        {
            //Debug.Log("条件buff已触发");
            var ok = value + _buffValue >= 0;
            //Debug.Log("ok："+ok);
            // 仅当结果变化时才触发，避免 Recalculate 期间反复副作用
            if (_lastResult != ok)
            {
                //Debug.Log("触发回调"+_callback);
                
                _lastResult = ok;
                Target.AfterRecalculate += trigger;

            }
           /// Debug.Log(value+"...."+_buffValue);
            return ok ? value + _buffValue : value;
        }

        public void trigger()
        {
            _callback?.Invoke(_lastResult == true);
            Target.AfterRecalculate -= trigger;
        }
    }
}