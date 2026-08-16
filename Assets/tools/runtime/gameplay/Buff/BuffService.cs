using System;
using Tools.Core;
using UnityEngine;

namespace tools.runtime.gameplay.Buff
{
    /// <summary>
    /// BuffService：统一的 Buff 工厂/查询入口。
    /// 
    /// 负责：
    /// - BuffId -> BuffSO
    /// - BuffId -> runtime buff（调用 BuffSO.CreateRuntime）
    /// 
    /// 不负责：
    /// - 自动寻找 Buffable<T> 并 Add（这需要 resolver/binder，属于下一层）
    /// </summary>
    public class BuffService:MonoBehaviour
    {
        public BuffServiceDatabase _db;

        private void Awake()
        {
            Services.Register(this);
        }

        /// <summary>
        /// 注入映射表（建议在游戏启动时设置一次）。
        /// </summary>
        public  void SetDatabase(BuffServiceDatabase db)
        {
            _db = db;
        }

        public  BuffServiceDatabase Database => _db;

        public  bool TryGetSO(BuffId id, out BuffSO so)
        {
            so = null;
            if (id == BuffId.None) return false;
            if (_db == null) return false;
            return _db.TryGet(id, out so);
        }

        public  BuffSO GetSO(BuffId id)
        {
            if (!TryGetSO(id, out var so))
                throw new InvalidOperationException($"[BuffService] BuffSO not found for id '{id}'. Did you call BuffService.SetDatabase()? ");
            return so;
        }

        /// <summary>
        /// 通过 BuffId 生成运行态 Buff。
        /// source 会透传给 BuffSO.CreateRuntime(source)。
        /// </summary>
        public  IRuntimeBuff CreateRuntime(BuffId id, object source = null,float time = 0)
        {
            var so = GetSO(id);
            //根据so获取类型，并转换为正确类型
            var buff = so.CreateRuntime(source);
            
            var t = buff.GetType();
            
            return so.CreateRuntime(source);
        }

        /// <summary>
        /// 便捷泛型：尝试按目标类型取运行态 buff。
        /// </summary>
        public  bool TryCreateRuntime<TBuff>(BuffId id, object source, out TBuff runtime) where TBuff : class
        {
            runtime = null;
            if (!TryGetSO(id, out var so)) return false;

            var obj = so.CreateRuntime(source);
            runtime = obj as TBuff;
            return runtime != null;
        }

        /// <summary>
        /// 便捷：从 IBuffTarget 获取 BuffManager 并执行一个添加动作。
        /// 这个方法本身不做 resolver；调用者提供 addAction 即可。
        /// </summary>
        public static bool WithManager(IBuffTarget target, Action<BuffManager> addAction)
        {
            if (target == null) return false;
            if (target.BuffManager == null) return false;
            addAction?.Invoke(target.BuffManager);
            return true;
        }
    }
}

