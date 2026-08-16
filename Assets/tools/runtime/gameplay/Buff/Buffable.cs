using System;
using System.Collections.Generic;
using UnityEngine;

namespace tools.runtime.gameplay.Buff
{
    //可buff接口
    public interface IBuffChangedNotifier
    {
        event Action Changed;
    }
    public class Buffable<T>: IBuffChangedNotifier
    {
        private T _baseValue;

        public T BaseValue
        {
            get
            {
                return _baseValue;
            }
            set
            {
                _baseValue = value;
                Recalculate();
            }
        }

        public T CurrentValue { get; private set; }

        private readonly List<Buff<T>> buffs = new();
        public Action<T> BuffChanged;
        public Action AfterRecalculate;

        // 记录每个 Buff 的“加入顺序”，用于同优先级(Order)的稳定结算
        private readonly Dictionary<Buff<T>, long> _buffSequence = new();
        private long _nextSequence = 0;

        // buffs 列表当前是否已按 (Order, sequence) 排序
        private bool _isSorted = true;

        /// <summary>
        /// 构造函数，初始化基础值和当前值
        /// </summary>
        public Buffable(T baseValue)
        {
            BaseValue = baseValue;
            CurrentValue = baseValue;
        }

        private void SortBuffsIfNeeded()
        {
            if (_isSorted) return;

            // 结算顺序：Order 越小越先结算；同 Order 按添加顺序稳定结算
            buffs.Sort((a, b) =>
            {
                var c = a.Order.CompareTo(b.Order);
                if (c != 0) return c;

                _buffSequence.TryGetValue(a, out var sa);
                _buffSequence.TryGetValue(b, out var sb);
                return sa.CompareTo(sb);
            });

            _isSorted = true;
        }

        /// 添加 Buff，如果同 ID 的 Buff 已存在则不添加
        public void AddBuff(Buff<T> buff)
        {
            if (buff == null) return;

            if (!buffs.Exists(b => b.Id == buff.Id))
            {
                buffs.Add(buff);
                buff.Target = this;
                _buffSequence[buff] = _nextSequence++;

                _isSorted = false;
                SortBuffsIfNeeded(); // 只在添加时排序一次

                Recalculate();
            }
        }

        /// 移除 Buff，根据 ID 查找并移除
        public void RemoveBuff(string id)
        {
            if (string.IsNullOrEmpty(id)) return;

            var removedAny = false;
            for (int i = buffs.Count - 1; i >= 0; i--)
            {
                if (buffs[i].Id == id)
                {
                    _buffSequence.Remove(buffs[i]);
                    buffs.RemoveAt(i);
                    removedAny = true;
                }
            }

            if (removedAny)
            {
                // 移除本身不会打乱已排序的顺序，但保险起见允许后续扩展：
                // 如果未来支持修改 Order，这里也能保证重新排序。
                _isSorted = false;
                SortBuffsIfNeeded();
            }

            Recalculate();
        }

        /// 重新计算当前值，应用所有 Buff 的修改
        public void Recalculate()
        {
            // 不在这里排序：排序仅在 Add/Remove 时做一次
            T value = BaseValue;
            foreach (var buff in buffs)
            {
                value = buff.Modify(value);
            }
            CurrentValue = value;
            BuffChanged?.Invoke(CurrentValue);
            Changed?.Invoke();
            AfterRecalculate?.Invoke();
        }

         public void SetBaseValue(Buffable<T> baseValue)
                {
                    BaseValue = baseValue.CurrentValue;
                    Recalculate();
                    //监听基础值的变化来协同更新
                    baseValue.BuffChanged += value =>
                    {
                        BaseValue = value;
                        Recalculate();
                    };
        
                }
        public void SetBaseValue(T newBaseValue)
        {
            BaseValue = newBaseValue;
            Recalculate();

            
            //如果基础值实现了变化事件
            if (BaseValue is IBuffChangedNotifier notifier)
            {
                notifier.Changed += Recalculate;
            }
        }

        //设置初始值的重载
       


        //以下是一些方便的隐式转换和运算符重载，使得 Buffable<T> 更易用：


        // 让 Buffable<T> 在大多数“读取值”的场景里像 T 一样使用
        // 例如：int hp = unit.HP;  或  Foo(unit.HP)
        public static implicit operator T(Buffable<T> v)
        {
            if (v == null) return default;
            return v.CurrentValue;
        }

        // 可选：允许从 T 直接得到 Buffable<T>
        // 例如：Buffable<int> hp = 100;
        public static implicit operator Buffable<T>(T baseValue) => new(baseValue);

        public override string ToString() => CurrentValue?.ToString() ?? "null";

        public override bool Equals(object obj)
        {
            // 尽量按 CurrentValue 的语义比较
            return Equals(CurrentValue, obj);
        }

        public override int GetHashCode() => CurrentValue?.GetHashCode() ?? 0;

        // 常见的比较运算（依赖 Comparer<T>.Default；若 T 不可比较会在运行时抛异常）
        public static bool operator >(Buffable<T> a, T b) => Comparer<T>.Default.Compare(a, b) > 0;
        public static bool operator <(Buffable<T> a, T b) => Comparer<T>.Default.Compare(a, b) < 0;
        public static bool operator >=(Buffable<T> a, T b) => Comparer<T>.Default.Compare(a, b) >= 0;
        public static bool operator <=(Buffable<T> a, T b) => Comparer<T>.Default.Compare(a, b) <= 0;


        public event Action Changed;
    }
}