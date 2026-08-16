using System;
using Tools.Core;
using tools.runtime.gameplay.Buff;
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Manager
{
    public class BuffGenerator:MonoBehaviour
    {
        private void Awake()
        {
            Services.Register(this);
        }
        
    //         public T GenerateBuff<T>(BuffId id ,object source = null,float time = 0) 
    //         {
    //             var buff = Services.Get<BuffService>().CreateRuntime(id,source,time) as Buff<T>;
    //             
    //             switch (id)
    //             {
    //                 case BuffId.Cold:
    //                     return (ColdBuff)buff;
    //                     
    //             }
    //             return buff;
    //         }
    }
}